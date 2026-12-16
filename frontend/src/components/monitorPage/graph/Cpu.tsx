import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import { SIZE } from "../../../lib/Constants";
import MetricsGraph from "./MetricsGraph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const Cpu = ({recentMetrics}: ArgProps) => {
    const cpuData = recentMetrics.flat().filter(metric =>
        metric.category === "cpu" &&
        metric.instanceId === "overall" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(cpuData);

    const metricName = cpuData.at(0)?.category + " " + cpuData.at(0)?.metricName;
    const unit = cpuData.at(0)?.unit;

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

export default Cpu;