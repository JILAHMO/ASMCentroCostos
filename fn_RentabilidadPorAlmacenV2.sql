USE [adASM]
GO

/****** Object:  UserDefinedFunction [dbo].[fn_RentabilidadPorAlmacenV2]    Script Date: 25/03/2026 08:46:32 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER   FUNCTION [dbo].[fn_RentabilidadPorAlmacenV2] (
    @CodigoAlmacen VARCHAR(20) = NULL
)
RETURNS TABLE
AS
RETURN (
    WITH CTE_DocumentosUnicos AS (
        -- Base para ventas y abonos
        SELECT DISTINCT CIDDOCUMENTO, CIDALMACEN 
        FROM admMovimientos
    ),
    CTE_DocsCostoValidos AS (
        SELECT CIDDOCUMENTO 
        FROM admDocumentos 
        WHERE CCANCELADO = 0 AND CIDDOCUMENTODE IN (19, 32, 34)
    ),
    CTE_Costos AS (
        SELECT 
            CIDALMACEN,
            SUM(Costo) AS CostoTotalIngresado
        FROM (
            SELECT MV.CIDALMACEN, MV.CTOTAL AS Costo
            FROM admMovimientos MV
            INNER JOIN CTE_DocsCostoValidos D ON MV.CIDDOCUMENTO = D.CIDDOCUMENTO
            WHERE MV.CAFECTAEXISTENCIA = 1
            UNION ALL
            SELECT MV2.CIDALMACEN, MV2.CTOTAL AS Costo
            FROM admMovimientos MV
            INNER JOIN CTE_DocsCostoValidos D ON MV.CIDDOCUMENTO = D.CIDDOCUMENTO
            INNER JOIN admMovimientos MV2 ON MV2.CIDMOVTOOWNER = MV.CIDMOVIMIENTO
            WHERE MV.CAFECTAEXISTENCIA = 2 
              AND MV2.CAFECTAEXISTENCIA = 1
              AND MV2.CMOVTOOCULTO = 1
        ) AS Unificado
        GROUP BY CIDALMACEN
    ),
    CTE_Ventas AS (
        SELECT 
            DU.CIDALMACEN,
            SUM(D.CTOTAL) AS TotalFacturado,
            SUM(D.CPENDIENTE) AS TotalPendiente
        FROM CTE_DocumentosUnicos DU
        INNER JOIN admDocumentos D ON DU.CIDDOCUMENTO = D.CIDDOCUMENTO
        WHERE D.CCANCELADO = 0 AND D.CIDDOCUMENTODE IN (3, 4)
        GROUP BY DU.CIDALMACEN
    ),
    CTE_Abonos AS (
        SELECT 
            DU.CIDALMACEN,
            SUM(AA.CIMPORTEABONO) AS TotalAbonado
        FROM CTE_DocumentosUnicos DU
        INNER JOIN admAsocCargosAbonos AA ON DU.CIDDOCUMENTO = AA.CIDDOCUMENTOCARGO
        INNER JOIN admDocumentos DP ON AA.CIDDOCUMENTOABONO = DP.CIDDOCUMENTO
        WHERE DP.CCANCELADO = 0 AND DP.CIDDOCUMENTODE IN (9, 12)
        GROUP BY DU.CIDALMACEN
    )
    SELECT 
        ALM.CIDALMACEN, 
        TRIM(ALM.CCODIGOALMACEN) AS CODIGOALMACEN, 
        ALM.CNOMBREALMACEN AS [CLIENTE],
        ALM.CTEXTOEXTRA1 AS [DESCRIPCION TRABAJO],
        TRIM(CV.CVALORCLASIFICACION) AS [STATUS],
        ALM.CFECHAALTAALMACEN AS [FECHA ALMACEN],
        COALESCE(C.CostoTotalIngresado, 0) AS [COSTO TOTAL INGRESADO],
        COALESCE(V.TotalFacturado, 0) AS [TOTAL FACTURADO],
        COALESCE(A.TotalAbonado, 0) AS [TOTAL ABONADO],
        COALESCE(V.TotalPendiente, 0) AS [PENDIENTE PAGO],
        CASE 
            WHEN COALESCE(V.TotalFacturado, 0) = 0 THEN 0
            ELSE ROUND(((V.TotalFacturado - COALESCE(C.CostoTotalIngresado, 0)) / V.TotalFacturado) * 100, 2)
        END AS [MARGEN UTILIDAD %]
    FROM admAlmacenes ALM
    LEFT JOIN CTE_Costos C ON ALM.CIDALMACEN = C.CIDALMACEN
    LEFT JOIN CTE_Ventas V ON ALM.CIDALMACEN = V.CIDALMACEN
    LEFT JOIN CTE_Abonos A ON ALM.CIDALMACEN = A.CIDALMACEN
    LEFT JOIN admClasificacionesValores CV ON CV.CIDVALORCLASIFICACION = ALM.CIDVALORCLASIFICACION1
    WHERE ALM.CCODIGOALMACEN NOT IN ('ASM', '1', '(Ninguno)', '999')
      AND (ALM.CCODIGOALMACEN = @CodigoAlmacen OR @CodigoAlmacen IS NULL)
);
GO

