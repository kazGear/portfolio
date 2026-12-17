import { Metric } from "../../../types/Monitor";
import { useEffect, useState } from "react";
interface ArgProps {
    recentMetrics: Metric[][] | null;
}

const Top = ({recentMetrics}: ArgProps) => {
    const [metricsTypeCount, setMetricsTypeCount] = useState<number | undefined>(undefined);
    const [lastCollectedAt, setLastCollectedAt] = useState<string | undefined>(undefined);

    useEffect(() => {
        const lastMetrics = recentMetrics?.pop();
        setMetricsTypeCount(lastMetrics?.length);
        setLastCollectedAt(lastMetrics?.pop()?.collectedAt);
    }, [recentMetrics]);

    return (
        <div>
            <p>Top</p>

            <div style={{ backgroundColor: "yellowgreen", width: "95%", margin: "10px", height: "100px" }}>
                <p style={{ textAlign: "left", marginLeft: "15px"}}>指標の種類数: {metricsTypeCount}</p>
            </div>
            <div style={{ backgroundColor: "yellowgreen", width: "95%", margin: "10px", height: "100px" }}>
                <p style={{ textAlign: "left", marginLeft: "15px"}}>指標の収集日時<br/>{lastCollectedAt}</p>
            </div>



        </div>
    )
};

export default Top;
