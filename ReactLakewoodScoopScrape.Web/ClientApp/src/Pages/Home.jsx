import { useEffect, useState } from "react";
import axios from "axios";

const LakewoodScoop = () => {
    const [posts, setPosts] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {

        const getPosts = async () => {
            try {
                const { data } = await axios.get("/api/LakewoodScoop/scrapelakewoodscoop",);

                setPosts(data);
            } catch (err) {
                if (err.name !== "AbortError") {
                    console.error(err);
                }
            } finally {
                setLoading(false);
            }
        };

        getPosts();
    }, []);

    if (loading) {
        return <div className="container mt-5 pt-4">Loading posts…</div>;
    }

    // if (error) {
    //     return (
    //         <div className="container mt-5 pt-4 alert alert-danger">
    //             {error}
    //         </div>
    //     );
    // }

    return (
        <div className="container mt-5 pt-4">
            <h2 className="mb-4">Lakewood Scoop</h2>

            {posts.length === 0 && <h4>No posts found.</h4>}
            {posts.length > 0 &&
                <div className="row">
                    {posts.map((post, index) => (
                        <div
                            className="col-md-6 col-lg-4 mb-4"
                            key={`${post.title}-${index}`}
                        >
                            <article className="card h-100">
                                {post.imageSource && (
                                    <img
                                        src={post.imageSource}
                                        className="card-img-top"
                                        alt=""
                                        style={{ objectFit: "cover", maxHeight: "240px" }}
                                    />
                                )}

                                <div className="card-body">
                                    <h5 className="card-title">
                                        <a href={post.url} target="_blank" rel="noreferrer">
                                            {post.title}
                                        </a>
                                    </h5>
                                    {post.text && (
                                        <p className="card-text">{post.text}</p>
                                    )}
                                </div>

                                <div className="card-footer text-muted">
                                    {post.commentsAmount} comments
                                </div>
                            </article>
                        </div>
                    ))}
                </div>
            }
        </div>
    );
};

export default LakewoodScoop;