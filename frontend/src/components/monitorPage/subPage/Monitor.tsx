import { MESSAGES } from "../../../lib/Constants";
import type { Metric, NivoLineData } from "../../../types/Monitor";
import MetricsGraph from "../graph/MetricsGraph";
import { GraphArea, GraphFrame, GraphHeader, GraphTitle } from "../parts/Graph";
import { SectionStack, Stat, Summary } from "../parts/Summary";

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
        <SectionStack>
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
            <GraphFrame>
                <GraphHeader>
                    <GraphTitle>GC ヒープサイズ（MB）</GraphTitle>
                    <span>{formatValue(toMB(latest), "MB", 1)}</span>
                </GraphHeader>
                { hasHeapData ? (
                    <div>
                        <GraphArea>
                            <MetricsGraph
                                data={heapData}
                                tickValues={5}
                                yScaleMin={0}
                                yScaleMax="auto"
                            />
                        </GraphArea>
                    </div>
                    ) :
                    <p>{ MESSAGES.WAITING_FOR_DATA }</p>
                }
            </GraphFrame>
            <GraphFrame>
                <GraphHeader>
                    <GraphTitle>GC停止時間（ms, 今回計測分）</GraphTitle>
                    <span>{formatValue(pausePoints.at(-1)?.y ?? null, "ms", 1)}</span>
                </GraphHeader>
                { hasPauseData ? (
                    <GraphArea>
                        <MetricsGraph
                            data={pauseData}
                            tickValues={5}
                            yScaleMin={0}
                            yScaleMax={pauseMax}
                        />
                    </GraphArea>
                    ) :
                    <p>{ MESSAGES.WAITING_FOR_DATA }</p>
                }
            </GraphFrame>
        </SectionStack>
    );
};

export default Monitor;
