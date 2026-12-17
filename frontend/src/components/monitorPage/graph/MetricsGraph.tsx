import { ResponsiveLine } from "@nivo/line";
import { NivoLineData } from "../../../types/Monitor";
import { COLORS } from "../../../lib/Constants";

interface ArgProps {
    data: NivoLineData[];
    tickValues: number[];
    yScaleMin: number;
    yScaleMax: number;
}

const MetricsGraph = (
    {data, tickValues, yScaleMin, yScaleMax}: ArgProps
): React.ReactElement => {
    return (
        <ResponsiveLine
            data={data}
            margin={{
                top: 20,
                right: 20,
                bottom: 20,
                left: 30,
            }}
            xScale={{ type: "point" }}
            yScale={{
                type: "linear",
                min: yScaleMin,
                max: yScaleMax
            }}
            axisBottom={null}
            axisLeft={{
                legendOffset: -40,
                legendPosition: "middle",
                tickValues: tickValues,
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
    )
}

export default MetricsGraph;