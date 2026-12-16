export interface Metric {
    category: string | null;
    metricName: string | null;
    metricType: string | null;
    collectedAt: string;
    value: number | null;
    unit: string | null;
    instanceId: string | null;
    others: unknown;
}