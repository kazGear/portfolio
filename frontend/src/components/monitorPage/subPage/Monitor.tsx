import styled from "styled-components";
import { COLORS, MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import MetricsGraph from "../graph/MetricsGraph";

const Layout = styled.div`
    display: grid;
    gap: 12px;
    width: 95%;
    margin: 0 auto;
    padding: 16px 0;
`;

const Summary = styled.dl`
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 8px;
    margin: 0;
`;

const Stat = styled.div`
    border: 1px solid ${COLORS.BORDER};
    padding: 8px;

    dt {
        font-size: 0.85rem;
        overflow-wrap: anywhere;
    }

    dd {
        margin: 8px 0 0;
        font-size: 1.1rem;
        font-variant-numeric: tabular-nums;
    }
`;

const ChartFrame = styled.section`
    min-width: 0;
    border: 1px solid ${COLORS.BORDER};
    padding: 12px;

    h2 {
        margin: 0;
        font-size: 1rem;
    }

    p {
        margin: 0;
        font-size: 0.85rem;
    }
`;

const ChartHeader = styled.div`
    display: flex;
    flex-wrap: wrap;
    justify-content: space-between;
    gap: 8px;
`;

const Chart = styled.div`
    height: 180px;
`;

interface ArgProps {
    recentMetrics: Metric[][];
}

const readValue = (metrics: Metric[] | undefined, metricName: string) => {
    const metric = metrics?.find(metric =>
        metric.category === "dotnet" &&
        metric.metricName === metricName
    );
    const value = metric?.value;
    return Number.isFinite(value) ? value : null;
};

const toMilliseconds = (latest: Metric[] | undefined, previous: Metric[] | undefined) => {
    const current = readValue(latest, "total_pause_time");
    const before = readValue(previous, "total_pause_time");

    if (current === null ||
        before === null ||
        current === undefined ||
        before === undefined ||
        current < before
    ) return null;

    return (current - before) * 1000;
};

const toMB = (metrics: Metric[] | undefined): (number | null) => {
    const bytes = readValue(metrics, "heap_size");
    if (bytes === undefined) return null;

    return bytes === null ? null : bytes / (1024 ** 2);
};

const formatValue = (value: number | null | undefined, unit: string, decimals = 0) => {
    return value === null || value === undefined ?
        "—"
        : `${value.toFixed(decimals)} ${unit}`;
}

const Monitor = ({ recentMetrics }: ArgProps) => {
    const latest = recentMetrics.at(-1);
    const pending = readValue(latest, "thread_pool_pending_work_item_count");
    const threads = readValue(latest, "thread_pool_thread_count");

    const heapPoints = recentMetrics.map((metric, index) => ({
        x: String(index + 1),
        y: toMB(metric),
    }));
    const heapData: NivoLineData[] = [{ id: "GC ヒープサイズ（MiB）", data: heapPoints }];
    const hasHeapData = heapPoints.some(point => point.y !== null);

    const pausePoints = recentMetrics.map((batch, index) => ({
        x: String(index + 1),
        y: toMilliseconds(batch, recentMetrics[index - 1]),
    }));
    const pauseData: NivoLineData[] = [{ id: "GC 停止時間（ms）", data: pausePoints }];
    const pauseMax = Math.max(1, ...pausePoints.map(point => point.y ?? 0));
    const hasPauseData = pausePoints.some(point => point.y !== null);

    return (
        <Layout>
            <Summary>
                <Stat>
                    <dt>スレッドプール<br/>待ち件数</dt>
                    <dd>{formatValue(pending, "件")}</dd>
                </Stat>
                <Stat>
                    <dt>スレッドプール<br/>スレッド数</dt>
                    <dd>{formatValue(threads, "本")}</dd>
                </Stat>
            </Summary>
            <ChartFrame>
                <ChartHeader>
                    <h2>GC ヒープサイズ（MB）</h2>
                    <span>{formatValue(toMB(latest), "MB", 1)}</span>
                </ChartHeader>
                { hasHeapData ? (
                    <div>
                        <Chart>
                            <MetricsGraph
                                data={heapData}
                                tickValues={5}
                                yScaleMin={0}
                                yScaleMax="auto"
                            />
                        </Chart>
                    </div>
                    ) :
                    <p>{ MESSAGES.WAITING_FOR_DATA }</p>
                }
            </ChartFrame>
            <ChartFrame>
                <ChartHeader>
                    <h2>GC停止時間（ms, 今回計測分）</h2>
                    <span>{formatValue(pausePoints.at(-1)?.y ?? null, "ms", 1)}</span>
                </ChartHeader>
                { hasPauseData ? (
                    <Chart>
                        <MetricsGraph
                            data={pauseData}
                            tickValues={5}
                            yScaleMin={0}
                            yScaleMax={pauseMax}
                        />
                    </Chart>
                    ) :
                    <p>{ MESSAGES.WAITING_FOR_DATA }</p>
                }
            </ChartFrame>
        </Layout>
    );
};

export default Monitor;
