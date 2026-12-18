import type { Metric } from "../../types/Monitor";

export const readMetricValue = (
    batch: Metric[] | undefined,
    category: string,
    metricName: string,
): number | null => {
    const value = batch?.find(metric =>
        metric.category === category && metric.metricName === metricName
    )?.value;

    return typeof value === "number" && Number.isFinite(value) ? value : null;
};
