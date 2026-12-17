interface ArgProps {
    metricName: string;
    unit: string;
}

const GraphTitle = ({metricName, unit}: ArgProps) => {
    return (
        <div>
            <span>{metricName}（{unit}）</span>
        </div>
    )
}

export default GraphTitle;