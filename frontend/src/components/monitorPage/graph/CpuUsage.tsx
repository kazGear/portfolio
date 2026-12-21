import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { MESSAGES } from "../../../lib/Constants";
interface ArgProps {
    recentMetrics: Metric[][];
}

const CpuUsage = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "cpu" &&
        metric.instanceId === "overall" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const latest = data.at(-1) ?? null;

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>CPU 使用率</GraphTitle>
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

export default CpuUsage;
