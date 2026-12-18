import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { readMetricValue } from "../readMetricValue";
import MetricsGraph from "./MetricsGraph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const CacheHitRate = ({ recentMetrics }: ArgProps) => {
    const points = recentMetrics.map((batch, index) => ({
        x: String(index + 1),
        y: readMetricValue(batch, "database", "cache_hit_rate"),
    }));
    const data: NivoLineData[] = [{ id: "キャッシュヒット率（%）", data: points }];
    const hasData = points.some(point => point.y !== null);
    const latest = points.at(-1)?.y ?? null;

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>キャッシュヒット率（%）</GraphTitle>
                <span>{latest === null ? "—" : `${latest.toFixed(1)} %`}</span>
            </GraphHeader>
            {hasData ? (
                <GraphArea>
                    <MetricsGraph
                        data={data}
                        tickValues={[0, 25, 50, 75, 100]}
                        yScaleMin={0}
                        yScaleMax={100}
                    />
                </GraphArea>
            ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
        </GraphFrame>
    );
};

export default CacheHitRate;
