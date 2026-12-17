import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import GraphTitle from "../parts/GraphTitle";
import GraphFrame from "../parts/GraphFrame";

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

    const metricName = data.at(0)?.category + " " + data.at(0)?.metricName;
    const unit = data.at(0)?.unit ?? "";

    return (
        <GraphFrame>
            <GraphTitle metricName={metricName} unit={unit} />
            <MetricsGraph
                data={dataForNivo}
                tickValues={[0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100]}
                yScaleMin={0}
                yScaleMax={100}/>
        </GraphFrame>
    )
};

export default MemoryUsage;