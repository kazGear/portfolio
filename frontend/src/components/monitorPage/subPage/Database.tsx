import type { Metric } from "../../../types/Monitor";
import CacheHitRate from "../graph/CacheHitRate";
import { SectionStack, Stat, Summary } from "../parts/Summary";
import { readMetricValue } from "../readMetricValue";

const summaryMetrics = [
    { name: "transactions_committed", label: "コミット累計", unit: "回" },
    { name: "transactions_rolled_back", label: "ロールバック累計", unit: "回" },
    { name: "temporary_bytes", label: "一時ファイル書き込み累計", unit: "B" },
    { name: "deadlocks", label: "デッドロック累計", unit: "回" },
] as const;

interface ArgProps {
    recentMetrics: Metric[][];
}

const Database = ({ recentMetrics }: ArgProps) => {
    const latest = recentMetrics.at(-1);

    return (
        <SectionStack>
            <Summary>
                {summaryMetrics.map(({ name, label, unit }) => {
                    const value = readMetricValue(latest, "database", name);
                    const formatted = value === null
                        ? "—"
                        : `${value.toLocaleString("ja-JP")} ${unit}`;

                    return (
                        <Stat key={name}>
                            <dt>{label}</dt>
                            <dd>{formatted}</dd>
                        </Stat>
                    );
                })}
            </Summary>
            <CacheHitRate recentMetrics={recentMetrics} />
        </SectionStack>
    );
};

export default Database;
