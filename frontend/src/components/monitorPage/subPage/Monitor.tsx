import type { Metric } from "../../../types/Monitor";
import GcPauseTime from "../graph/GcPauseTime";
import GcHeapSize from "../graph/GcHeapSize";
import { SectionStack, Stat, Summary } from "../parts/Summary";
import { readMetricValue } from "../readMetricValue";

interface ArgProps {
    recentMetrics: Metric[][];
}

const formatValue = (value: number | null | undefined, unit: string, decimals = 0) => {
    return value === null || value === undefined ?
        "—"
        : `${value.toFixed(decimals)} ${unit}`;
}

const Monitor = ({ recentMetrics }: ArgProps) => {
    const latest = recentMetrics.at(-1);
    const pending = readMetricValue(latest, "dotnet", "thread_pool_pending_work_item_count");
    const threads = readMetricValue(latest, "dotnet", "thread_pool_thread_count");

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
            <GcHeapSize recentMetrics={recentMetrics} />
            <GcPauseTime recentMetrics={recentMetrics} />
        </SectionStack>
    );
};

export default Monitor;
