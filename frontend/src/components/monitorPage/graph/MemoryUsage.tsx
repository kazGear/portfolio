import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { MESSAGES } from "../../../lib/Constants";

interface ArgProps {
    recentMetrics: Metric[][];
}

const MemoryUsage = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "memory" &&
        metric.metricName === "usage_rate" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const latest = data.at(-1) ?? null;

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>Memory 使用率</GraphTitle>
                <span>{ latest === null ? "-" : `${latest.value?.toFixed(0)} %`}</span>
            </GraphHeader>
            { dataForNivo.length > 0 ? (
                <GraphArea>
                    <MetricsGraph
                        data={dataForNivo}
                        tickValues={5}
                        yScaleMin={0}
                        yScaleMax={100}
                    />
                </GraphArea>
            ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
        </GraphFrame>
    )
};

export default MemoryUsage;
