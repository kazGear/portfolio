import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import GraphTitle from "../parts/GraphTitle";
import GraphFrame from "../parts/GraphFrame";

interface ArgProps {
    recentMetrics: Metric[][];
}

const NetworkSent = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "network" &&
        metric.metricName === "sent" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const unit = data.at(0)?.unit ?? "";

    return (
        <GraphFrame>
            <GraphTitle metricName={"Network 受信量"} unit={unit} />
            <MetricsGraph
                data={dataForNivo}
                tickValues={5}
                yScaleMin={0}
                yScaleMax="auto" />
        </GraphFrame>
    )
};

export default NetworkSent;
