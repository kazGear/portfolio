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

/*
nivo/line に渡す型
[
    {
        id: "CPU",
        data: [
            { x: "10:00", y: 20 },
            { x: "10:01", y: 50 },
            { x: "10:02", y: 28 },
        ],
    },
]
*/
export interface NivoLineNode {
    x: string;
    y: number | null;
}

export interface NivoLineData {
    id: string;
    data: NivoLineNode[];
}