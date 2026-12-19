import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import MetricsGraph from "./MetricsGraph";

const usageMetrics = {
    cpu: { name: "docker_cpu_usage", title: "CPU 使用率" },
    memory: { name: "docker_memory_usage_percent", title: "メモリ使用率" },
} as const;

interface ArgProps {
    recentMetrics: Metric[][];
    container: string;
    resource: keyof typeof usageMetrics;
    yScaleMax: number;
}

export const getDockerCpuScaleMax = (
    recentMetrics: Metric[][],
    containers: readonly string[],
): number => {
    let peak = 100;

    for (const batch of recentMetrics) {
        for (const metric of batch) {
            if (metric.category === "docker" &&
                metric.metricName === usageMetrics.cpu.name &&
                metric.instanceId !== null &&
                containers.includes(metric.instanceId) &&
                typeof metric.value === "number" &&
                Number.isFinite(metric.value)
            ) {
                peak = Math.max(peak, metric.value);
            }
        }
    }

    return Math.ceil(peak / 100) * 100;
};

const DockerUsage = ({ recentMetrics, container, resource, yScaleMax }: ArgProps) => {
    const { name, title } = usageMetrics[resource];
    const points = recentMetrics.map((batch, index) => {
        const value = batch.find(metric =>
            metric.category === "docker" &&
            metric.metricName === name &&
            metric.instanceId === container
        )?.value;

        return {
            x: String(index + 1),
            y: typeof value === "number" && Number.isFinite(value) ? value : null,
        };
    });
    const data: NivoLineData[] = [{ id: title, data: points }];
    const hasData = points.some(point => point.y !== null);
    const latest = points.at(-1)?.y ?? null;
    const tickValues = [0, 0.25, 0.5, 0.75, 1].map(ratio => yScaleMax * ratio);

    return (
        <GraphFrame>
            <GraphHeader>
                <GraphTitle>{title}</GraphTitle>
                <span>{latest === null ? "—" : `${latest.toFixed(1)}%`}</span>
            </GraphHeader>
            {hasData ? (
                <GraphArea>
                    <MetricsGraph
                        data={data}
                        tickValues={tickValues}
                        yScaleMin={0}
                        yScaleMax={yScaleMax}
                    />
                </GraphArea>
            ) : <p>{MESSAGES.WAITING_FOR_DATA}</p>}
        </GraphFrame>
    );
};

export default DockerUsage;
