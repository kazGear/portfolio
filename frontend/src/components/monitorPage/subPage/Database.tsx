import styled from "styled-components";
import { COLORS, MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import MetricsGraph from "../graph/MetricsGraph";

const Layout = styled.div`
    display: grid;
    gap: 12px;
    width: 95%;
    margin: 0 auto;
    padding: 16px 0;
`;

const Summary = styled.dl`
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 8px;
    margin: 0;
`;

const Stat = styled.div`
    border: 1px solid ${COLORS.BORDER};
    padding: 8px;
    overflow-wrap: anywhere;

    dt {
        font-size: 0.85rem;
    }

    dd {
        margin: 8px 0 0;
        font-size: 1.1rem;
        font-variant-numeric: tabular-nums;
    }
`;

const ChartFrame = styled.section`
    min-width: 0;
    border: 1px solid ${COLORS.BORDER};
    padding: 12px;

    h2 {
        margin: 0;
        font-size: 1rem;
    }

    p {
        margin: 8px 0 0;
        font-size: 0.85rem;
    }
`;

const ChartHeader = styled.div`
    display: flex;
    flex-wrap: wrap;
    justify-content: space-between;
    gap: 8px;
`;

const Chart = styled.div`
    height: 180px;
`;

const summaryMetrics = [
    { name: "transactions_committed", label: "コミット累計", unit: "回" },
    { name: "transactions_rolled_back", label: "ロールバック累計", unit: "回" },
    { name: "temporary_bytes", label: "一時ファイル書き込み累計", unit: "B" },
    { name: "deadlocks", label: "デッドロック累計", unit: "回" },
] as const;

const readValue = (metrics: Metric[] | undefined, metricName: string): number | null => {
    const metric = metrics?.find(metric =>
        metric.category === "database" && metric.metricName === metricName
    );

    const value = metric?.value;
    return typeof value === "number" && Number.isFinite(value) ? value : null;
};

interface ArgProps {
    recentMetrics: Metric[][];
}

const Database = ({ recentMetrics }: ArgProps) => {
    const latest = recentMetrics.at(-1);

    const cacheHitPoints = recentMetrics.map((batch, index) => ({
        x: String(index + 1),
        y: readValue(batch, "cache_hit_rate"),
    }));
    const cacheHitData: NivoLineData[] = [
        { id: "キャッシュヒット率（%）", data: cacheHitPoints },
    ];
    const hasCacheHitData = cacheHitPoints.some(point => point.y !== null);
    const cacheHitRate = cacheHitPoints.at(-1)?.y ?? null;

    return (
        <Layout>
            <Summary>
                {summaryMetrics.map(({ name, label, unit }) => {
                    const value = readValue(latest, name);
                    const formatted = value === null
                        ? "—"
                        : `${value.toLocaleString("ja-JP")} ${unit}`;

                    return (
                        <Stat key={name}>
                            <dt>{label}</dt>
                            <dd>{formatted}</dd>
                        </Stat>
                    );
                })}
            </Summary>
            <ChartFrame>
                <ChartHeader>
                    <h2>キャッシュヒット率（%）</h2>
                    <span>{cacheHitRate === null ? "—" : `${cacheHitRate.toFixed(1)} %`}</span>
                </ChartHeader>
                {hasCacheHitData ? (
                    <Chart>
                        <MetricsGraph
                            data={cacheHitData}
                            tickValues={[0, 25, 50, 75, 100]}
                            yScaleMin={0}
                            yScaleMax={100}
                        />
                    </Chart>
                ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
            </ChartFrame>
        </Layout>
    );
};

export default Database;
