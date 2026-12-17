import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import GraphTitle from "../parts/GraphTitle";
import GraphFrame from "../parts/GraphFrame";

interface ArgProps {
    recentMetrics: Metric[][];
}

const NetworkReceived = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "network" &&
        metric.metricName === "receive" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const metricName = data.at(0)?.category + " " + data.at(0)?.metricName;
    const unit = data.at(0)?.unit ?? "";

    return (
        <GraphFrame>
            <GraphTitle metricName={metricName} unit={unit} />
            <MetricsGraph
                data={dataForNivo}
                tickValues={5}
                yScaleMin={0}
                yScaleMax="auto" />
        </GraphFrame>
    )
};

export default NetworkReceived;