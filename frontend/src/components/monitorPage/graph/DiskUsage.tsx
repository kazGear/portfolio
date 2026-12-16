import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import { SIZE } from "../../../lib/Constants";
import MetricsGraph from "./MetricsGraph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const DiskUsage = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "disk" &&
        metric.metricName === "usage_rate" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);
console.log(dataForNivo);

    const metricName = data.at(0)?.category + " " + data.at(0)?.metricName;
    const unit = data.at(0)?.unit;

    return (
        <div style={{ height: SIZE.MONITOR_GRAPH_HEIGHT }}>
            <span>{metricName}（{unit}）</span><br/>
            <MetricsGraph
                data={dataForNivo}
                tickValues={[0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100]}
                yScaleMin={0}
                yScaleMax={100}/>
        </div>
    )
};

export default DiskUsage;