import styled from "styled-components";
import { COLORS, MESSAGES } from "../../../lib/Constants";
import type { Metric } from "../../../types/Monitor";
import { GraphTitle } from "../parts/Graph";

const RankingFrame = styled.div`
    display: grid;
    gap: 10px;
    width: 95%;
    margin: 0 auto;
    padding: 16px 0;
`;

const RankingSection = styled.section`
    border: 1px solid ${COLORS.BORDER};
    padding: 10px;

    p {
        margin: 0px 0px 6px 2px;
    }
`;

const RankingTable = styled.table`
    width: 100%;
    margin-top: 5px;
    table-layout: fixed;
    border-collapse: collapse;
    text-align: left;

    th, td {
        padding: 2px 4px;
        border-bottom: 1px solid ${COLORS.BORDER};
        font-size: 14px;
    }

    th:first-child {
        width: 30px;
    }

    th:last-child {
        width: 40%;
        text-align: right;
    }
`;

const ProcessName = styled.td`
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
`;

const Usage = styled.div`
    display: grid;
    grid-template-columns: minmax(0, 1fr) auto;
    align-items: center;
    gap: 4px;
    text-align: right;

    span {
        min-width: 6ch;
    }
`;

const UsageTrack = styled.div`
    height: 6px;
    background: ${COLORS.DARK_BACKGROUND};
    border: 1px solid ${COLORS.BORDER};
    overflow: hidden;

    div {
        height: 100%;
        background: ${COLORS.BUTTON};
    }
`;

type UsageMetric = Metric & { value: number };
const rankingSize = 10;

const hasResource = (metric: Metric, resource: string): boolean => {
    const hasResource =
        typeof metric.others === "object" &&
        metric.others !== null &&
        "resource" in metric.others &&
        metric.others.resource === resource;
    return hasResource;
}

const isUsageMetric = (metric: Metric): metric is UsageMetric => {
    const isUsage =
        metric.category === "process" &&
        metric.unit === "%" &&
        metric.value !== null;
    return isUsage;
}

const getRankings = (metrics: Metric[]) => {
    const usageMetrics = metrics.filter(isUsageMetric);

    return {
        cpu: usageMetrics.filter(metric => hasResource(metric, "cpu")).slice(0, rankingSize),
        memory: usageMetrics.filter(metric => hasResource(metric, "memory")).slice(0, rankingSize),
    };
};

interface RankingProps {
    title: string;
    metrics: UsageMetric[];
}

const Ranking = ({ title, metrics }: RankingProps) => {
    const maxRate = Math.max(100, ...metrics.map(m => m.value));

    return (
        <RankingSection aria-label={title}>
            <GraphTitle>{title}</GraphTitle>
            {metrics.length === 0 ? <p>{ MESSAGES.WAITING_FOR_DATA }</p> : (
                <RankingTable>
                    <thead>
                        <tr>
                            <th scope="col">順位</th>
                            <th scope="col">プロセス名</th>
                            <th scope="col">使用率</th>
                        </tr>
                    </thead>
                    <tbody>
                        {metrics.map((item, index) => (
                            <tr key={item.instanceId ?? index}>
                                <td>{index + 1}</td>
                                <ProcessName title={item.metricName ?? undefined}>
                                    {item.metricName || "—"}
                                </ProcessName>
                                <td>
                                    <Usage>
                                        <UsageTrack aria-hidden="true">
                                            <div style={{
                                                width: `${Math.max(0, item.value) / maxRate * 100}%`
                                            }} />
                                        </UsageTrack>
                                        <span>{item.value.toFixed(1)}%</span>
                                    </Usage>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </RankingTable>
            )}
        </RankingSection>
    );
};

interface ArgProps {
    recentMetrics: Metric[][];
}

const Process = ({ recentMetrics }: ArgProps) => {
    const latestMetrics = recentMetrics.at(-1) ?? [];
    const { cpu, memory } = getRankings(latestMetrics);

    return (
        <RankingFrame>
            <Ranking title="CPU 使用率 TOP 10" metrics={cpu} />
            <Ranking title="メモリ使用率 TOP 10" metrics={memory} />
        </RankingFrame>
    );
};

export default Process;