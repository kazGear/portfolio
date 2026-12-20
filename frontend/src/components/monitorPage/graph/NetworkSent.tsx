import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import { Graph } from "../parts/Graph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const NetworkSent = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "network" &&
        metric.metricName === "sent" &&
        metric.value !== null &&
        metric.instanceId === null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const unit = data.at(0)?.unit ?? "";

    return (
        <Graph metricName="Network 送信量" unit={unit}>
            <MetricsGraph
                data={dataForNivo}
                tickValues={5}
                yScaleMin={0}
                yScaleMax="auto" />
        </Graph>
    )
};

export default NetworkSent;
