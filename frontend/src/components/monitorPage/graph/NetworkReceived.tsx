import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import { Graph } from "../parts/Graph";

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

    const unit = data.at(0)?.unit ?? "";

    return (
        <Graph metricName="Network 受信量" unit={unit}>
            <MetricsGraph
                data={dataForNivo}
                tickValues={5}
                yScaleMin={0}
                yScaleMax="auto" />
        </Graph>
    )
};

export default NetworkReceived;
