
import { notFound } from 'next/navigation'

async function getPost(slug:string){
  const r = await fetch(process.env.NEXT_PUBLIC_API_BASE + '/api/posts/slug/' + slug, { cache: 'no-store' })
  if(!r.ok) return null; return r.json()
}

export default async function PostPage({ params }:{ params: { slug: string } }){
  const post = await getPost(params.slug)
  if(!post) return notFound()
  return (
    <article>
      <h1>{post.title}</h1>
      <p><em>{new Date(post.createdAt).toLocaleString()}</em></p>
      <div style={{whiteSpace:'pre-wrap'}}>{post.content}</div>
    </article>
  )
}
