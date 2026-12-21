import { createMetricsForNivo } from "../../../lib/CommonLogic";
import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import MetricsGraph from "./MetricsGraph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const CacheHitRate = ({ recentMetrics }: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "database" &&
        metric.metricName === "cache_hit_rate" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const latest = dataForNivo.at(-1)?.data.at(-1) ?? null;

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>キャッシュヒット率</GraphTitle>
                <span>{latest === null ? "—" : `${latest.y?.toFixed(1)} %`}</span>
            </GraphHeader>
            { dataForNivo.length > 0 ? (
                <GraphArea>
                    <MetricsGraph
                        data={dataForNivo}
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
