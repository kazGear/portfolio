import styled from "styled-components";
import type { Metric } from "../../../types/Monitor";
import DockerUsage, { getDockerCpuScaleMax } from "../graph/DockerUsage";
import { GraphArea } from "../parts/Graph";
import { SectionStack } from "../parts/Summary";

const containers = ["public-api", "private-api", "nginx", "monitor"];

const ContainerSection = styled.section`
    min-width: 0;
`;

const ContainerTitle = styled.h2`
    margin: 0 0 8px;
    font-size: 1rem;
`;

const GraphRow = styled.div`
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 12px;

    ${GraphArea} {
        height: 135px;
    }
`;

interface ArgProps {
    recentMetrics: Metric[][];
}

const Docker = ({ recentMetrics }: ArgProps) => {
    const cpuScaleMax = getDockerCpuScaleMax(recentMetrics, containers);

    return (
        <SectionStack>
            {containers.map(container => (
                <ContainerSection key={container} aria-label={container}>
                    <ContainerTitle>{container}</ContainerTitle>
                    <GraphRow>
                        <DockerUsage
                            recentMetrics={recentMetrics}
                            container={container}
                            resource="cpu"
                            yScaleMax={cpuScaleMax}
                        />
                        <DockerUsage
                            recentMetrics={recentMetrics}
                            container={container}
                            resource="memory"
                            yScaleMax={100}
                        />
                    </GraphRow>
                </ContainerSection>
            ))}
        </SectionStack>
    );
};

export default Docker;
