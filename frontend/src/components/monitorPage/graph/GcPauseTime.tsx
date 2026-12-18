import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { readMetricValue } from "../readMetricValue";
import MetricsGraph from "./MetricsGraph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const pauseMilliseconds = (batch: Metric[], previous: Metric[] | undefined): number | null => {
    const current = readMetricValue(batch, "dotnet", "total_pause_time");
    const before = readMetricValue(previous, "dotnet", "total_pause_time");
    if (current === null || before === null || current < before) return null;

    return (current - before) * 1000;
};

const GcPauseTime = ({ recentMetrics }: ArgProps) => {
    const points = recentMetrics.map((batch, index) => ({
        x: String(index + 1),
        y: pauseMilliseconds(batch, recentMetrics[index - 1]),
    }));
    const data: NivoLineData[] = [{ id: "GC 停止時間（ms）", data: points }];
    const hasData = points.some(point => point.y !== null);
    const latest = points.at(-1)?.y ?? null;
    const maxPause = Math.max(1, ...points.map(point => point.y ?? 0));

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>GC停止時間（ms, 今回計測分）</GraphTitle>
                <span>{latest === null ? "—" : `${latest.toFixed(1)} ms`}</span>
            </GraphHeader>
            {hasData ? (
                <GraphArea>
                    <MetricsGraph
                        data={data}
                        tickValues={5}
                        yScaleMin={0}
                        yScaleMax={maxPause}
                    />
                </GraphArea>
            ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
        </GraphFrame>
    );
};

export default GcPauseTime;
