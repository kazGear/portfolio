import { Metric, NivoLineData } from "../../../types/Monitor";
import { createMetricsForNivo } from "../../../lib/CommonLogic";
import MetricsGraph from "./MetricsGraph";
import { Graph } from "../parts/Graph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const SwapUsage = ({recentMetrics}: ArgProps) => {
    const data = recentMetrics.flat().filter(metric =>
        metric.category === "swap" &&
        metric.metricName === "usage_rate" &&
        metric.value !== null
    );
    const dataForNivo: NivoLineData[] = createMetricsForNivo(data);

    const unit = data.at(0)?.unit ?? "";

    return (
        <div>
            <Graph metricName="Swap 使用率" unit={unit}>
                <MetricsGraph
                    data={dataForNivo}
                    tickValues={[0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100]}
                    yScaleMin={0}
                    yScaleMax={100}/>
            </Graph>
        </div>
    )
};

export default SwapUsage;
