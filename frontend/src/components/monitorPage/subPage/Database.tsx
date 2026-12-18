import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import MetricsGraph from "../graph/MetricsGraph";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { SectionStack, Stat, Summary } from "../parts/Summary";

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
        <SectionStack>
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
            <GraphFrame>
                <GraphHeader>
                    <GraphTitle>キャッシュヒット率（%）</GraphTitle>
                    <span>{cacheHitRate === null ? "—" : `${cacheHitRate.toFixed(1)} %`}</span>
                </GraphHeader>
                {hasCacheHitData ? (
                    <GraphArea>
                        <MetricsGraph
                            data={cacheHitData}
                            tickValues={[0, 25, 50, 75, 100]}
                            yScaleMin={0}
                            yScaleMax={100}
                        />
                    </GraphArea>
                ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
            </GraphFrame>
        </SectionStack>
    );
};

export default Database;
