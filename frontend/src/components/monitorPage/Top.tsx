const arr = [1, 2, 3, 4, 5, 6, 7, 8];

const Top = () => {
    return (
        <div>
            <p>Top</p>
                <div style={{ display: "flex"}}>
                {
                    arr.map(e =>
                        <div key={e} style={{ backgroundColor: "yellowgreen", width: "50%" }}>
                            <p>{e}</p>
                        </div>
                    )
                }
                </div>
        </div>
    )
};

export default Top;