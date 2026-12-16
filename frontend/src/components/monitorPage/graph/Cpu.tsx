import { Metric, NivoLineData } from "../../../types/Monitor";
import { ResponsiveLine } from "@nivo/line";
import { COLORS, MONITOR_NIVO } from "../../../lib/Constants";
import { createMetricsForNivo } from "../../../lib/CommonLogic";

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
        <div style={{ height: MONITOR_NIVO.GRAPH_HEIGHT }}>
            <span>{metricName}（{unit}）</span><br/>
            <ResponsiveLine
                data={dataForNivo}
                margin={MONITOR_NIVO.MARGIN}
                xScale={{ type: MONITOR_NIVO.X_SCALE_TYPE }}
                yScale={{
                    type: MONITOR_NIVO.Y_SCALE_TYPE,
                    min: 0,
                    max: 100
                }}
                axisBottom={MONITOR_NIVO.AXIS_BOTTOM}
                axisLeft={{
                    legendOffset: MONITOR_NIVO.LEGEND_OFFSET,
                    legendPosition: MONITOR_NIVO.LEGEND_POSITION,
                    tickValues: MONITOR_NIVO.TICK_VALUES_PERCENT,
                }}
                useMesh={true}
                enableGridX={false}
                animate={false}
                theme={{
                    text: {
                        fill: COLORS.BRIGHT_FONT,
                    },
                }}
            />
        </div>
    )
};

export default Cpu;