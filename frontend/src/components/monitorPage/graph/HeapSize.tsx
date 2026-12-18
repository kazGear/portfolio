import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { readMetricValue } from "../readMetricValue";
import MetricsGraph from "./MetricsGraph";

interface ArgProps {
    recentMetrics: Metric[][];
}

const heapSize = (batch: Metric[]): number | null => {
    const bytes = readMetricValue(batch, "dotnet", "heap_size");
    return bytes === null ? null : bytes / (1024 ** 2);
};

const HeapSize = ({ recentMetrics }: ArgProps) => {
    const points = recentMetrics.map((batch, index) => ({
        x: String(index + 1),
        y: heapSize(batch),
    }));
    const data: NivoLineData[] = [{ id: "GC ヒープサイズ（MiB）", data: points }];
    const hasData = points.some(point => point.y !== null);
    const latest = points.at(-1)?.y ?? null;

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>GC ヒープサイズ（MB）</GraphTitle>
                <span>{latest === null ? "—" : `${latest.toFixed(1)} MB`}</span>
            </GraphHeader>
            {hasData ? (
                <GraphArea>
                    <MetricsGraph
                        data={data}
                        tickValues={5}
                        yScaleMin={0}
                        yScaleMax="auto"
                    />
                </GraphArea>
            ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
        </GraphFrame>
    );
};

export default HeapSize;
