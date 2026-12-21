import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { MESSAGES } from "../../../lib/Constants";

interface ArgProps {
    recentMetrics: Metric[][];
}

const NetworkReceived = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "network" &&
        metric.metricName === "receive" &&
        metric.value !== null &&
        metric.instanceId === null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const latest = data.at(-1) ?? null;

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>Network 受信量</GraphTitle>
                <span>{ latest === null ? "-" : `${latest.value?.toLocaleString()} B`}</span>
            </GraphHeader>
            { dataForNivo.length > 0 ? (
                <GraphArea>
                    <MetricsGraph
                        data={dataForNivo}
                        tickValues={5}
                        yScaleMin={0}
                        yScaleMax={"auto"}
                    />
                </GraphArea>
            ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
        </GraphFrame>
    )
};

export default NetworkReceived;
