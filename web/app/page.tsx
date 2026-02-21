
async function getPosts(){
  const r = await fetch(process.env.NEXT_PUBLIC_API_BASE + '/api/posts', { cache: 'no-store' })
  return r.json()
}
export default async function Home(){
  const posts = await getPosts()
  return (
    <main>
      <h1>Blog</h1>
      <ul>
        {posts.map((p:any)=> (
          <li key={p.id}>
            <a href={'/p/'+p.slug}><strong>{p.title}</strong></a>
            <div>{p.excerpt}</div>
          </li>
        ))}
      </ul>
    </main>
  )
}
