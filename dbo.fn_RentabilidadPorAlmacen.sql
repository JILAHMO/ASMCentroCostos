CREATE OR ALTER FUNCTION dbo.fn_RentabilidadPorAlmacen (
    @CodigoAlmacen VARCHAR(20) = NULL -- NULL para traer todos
)
RETURNS TABLE
AS
RETURN 
(
    WITH CTE_DocumentosUnicos AS (
        -- el total del encabezado por cada partida (movimiento).
        SELECT DISTINCT CIDDOCUMENTO, CIDALMACEN 
        FROM admMovimientos
    ),
    CTE_Costos AS (
        -- Sumamos costos (19, 32) directamente de movimientos
        SELECT 
            MV.CIDALMACEN,
            SUM(MV.CTOTAL) AS CostoTotalIngresado
        FROM admMovimientos MV
        INNER JOIN admDocumentos D ON MV.CIDDOCUMENTO = D.CIDDOCUMENTO
        WHERE D.CCANCELADO = 0 AND D.CIDDOCUMENTODE IN (19, 32)
        GROUP BY MV.CIDALMACEN
    ),
    CTE_Ventas AS (
        -- Sumamos ventas (3, 4) usando la relación única para no multiplicar totales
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
        -- Sumamos abonos ligándolos a través de los documentos únicos del almacén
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