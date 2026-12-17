interface ArgProps {
    metricName: string;
    unit: string;
}

const GraphTitle = ({metricName, unit}: ArgProps) => {
    return (
        <div>
            <p style={{
                whiteSpace: "nowrap",
                overflow: "hidden",
                textOverflow: "ellipsis",
                margin: "5px 0px 5px 10px",
            }}>
                {metricName}（{unit}）
            </p>
        </div>
    )
}

export default GraphTitle;