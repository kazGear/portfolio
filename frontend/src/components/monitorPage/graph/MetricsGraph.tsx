import { ResponsiveLine } from "@nivo/line";
import { NivoLineData } from "../../../types/Monitor";
import { COLORS } from "../../../lib/Constants";

interface ArgProps {
    data: NivoLineData[];
    tickValues: number | number[];
    yScaleMin: number;
    yScaleMax: number | "auto";
}

const MetricsGraph = (
    {data, tickValues, yScaleMin, yScaleMax}: ArgProps
): React.ReactElement => {
    return (
        <ResponsiveLine
            data={data}
            margin={{
                top: 15,
                right: 8,
                bottom: 8,
                left: 45,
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
            enablePoints={false}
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
