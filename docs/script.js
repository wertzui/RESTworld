(() => {
  "use strict";

  /* ---------- tiny syntax highlighter ---------- */
  const esc = (s) => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
  const span = (cls, s) => `<span class="tk-${cls}">${esc(s)}</span>`;

  const CS_KEYWORDS = "public|private|protected|internal|class|record|struct|interface|var|await|async|new|using|override|partial|return|true|false|required|static|string|long|int|bool|void|null|is|namespace|readonly|abstract|sealed|this|base|where|get|set|op";
  const rules = {
    cs: new RegExp(
      [
        "(\\/\\/[^\\n]*)",                                  // 1 comment
        "(\"(?:[^\"\\\\\\n]|\\\\.)*\")",                    // 2 string
        `(\\b(?:${CS_KEYWORDS})\\b)`,                       // 3 keyword
        "(\\b(?:Add|Use|Map|With|Migrate)[A-Za-z]*(?=[<(]))", // 4 registration methods
        "(\\b[A-Z][A-Za-z0-9_]*(?=\\())",                   // 5 method call
        "(\\b[A-Z][A-Za-z0-9_]*\\b)",                       // 6 type
        "(\\b\\d+(?:\\.\\d+)?\\b)"                          // 7 number
      ].join("|"), "g"),
    json: new RegExp(
      [
        "(\\/\\/[^\\n]*)",
        "(\"(?:[^\"\\\\\\n]|\\\\.)*\"(?=\\s*:))",           // 2 key
        "(\"(?:[^\"\\\\\\n]|\\\\.)*\")",                    // 3 string
        "(\\b(?:true|false|null)\\b)",                      // 4 literal
        "(-?\\b\\d+(?:\\.\\d+)?\\b)"                        // 5 number
      ].join("|"), "g"),
    ts: new RegExp(
      [
        "(\\/\\/[^\\n]*)",
        "(\"(?:[^\"\\\\\\n]|\\\\.)*\"|'(?:[^'\\\\\\n]|\\\\.)*')",
        "(\\b(?:export|const|let|import|from|return|true|false|null|new)\\b)",
        "(\\b[A-Za-z$_][\\w$]*(?=\\s*:))",
        "(\\b[A-Z][A-Za-z0-9_]*\\b)"
      ].join("|"), "g"),
    sh: new RegExp(
      [
        "(#[^\\n]*)",
        "((?:^|\\n)[ \\t]*(?:dotnet|copilot|npm|>))",
        "(\"(?:[^\"\\\\\\n]|\\\\.)*\")",
        "(\\b[A-Z][A-Za-z0-9_]*(?=\\())",
        "(\\b(?:builder|app)\\b)"
      ].join("|"), "g"),
    html: new RegExp(
      [
        "(<!--[\\s\\S]*?-->)",                              // 1 comment
        "(<\\/?[a-z][a-z0-9-]*)",                           // 2 tag open
        "(\\s[\\[(]?[A-Za-z][\\w.-]*[\\])]?(?==))",         // 3 attribute
        "(\"[^\"]*\"|'[^']*')",                             // 4 value
        "(\\/?>)"                                           // 5 tag close
      ].join("|"), "g"),
  };
  const classes = {
    cs: [null, "c", "s", "k", "f", "f", "t", "n"],
    json: [null, "c", "key", "s", "k", "n"],
    ts: [null, "c", "s", "k", "key", "t"],
    sh: [null, "c", "cmd", "s", "f", "k"],
    html: [null, "c", "tag", "attr", "s", "tag"],
  };

  function highlight(code, lang) {
    const re = rules[lang];
    if (!re) return esc(code);
    re.lastIndex = 0;
    let out = "", last = 0, m;
    while ((m = re.exec(code))) {
      if (m[0] === "") { re.lastIndex++; continue; }
      out += esc(code.slice(last, m.index));
      let idx = 1;
      while (idx < m.length && m[idx] === undefined) idx++;
      out += span(classes[lang][idx] || "p", m[0]);
      last = m.index + m[0].length;
    }
    return out + esc(code.slice(last));
  }

  function render(el, code, lang) {
    el.innerHTML = `<pre><code>${highlight(code.replace(/^\n/, ""), lang)}</code></pre>`;
  }

  document.querySelectorAll(".code[data-lang]").forEach((el) => {
    const src = el.querySelector("script[type='text/plain']");
    if (src) render(el, src.textContent, el.dataset.lang);
  });

  /* ---------- tabs ---------- */
  document.querySelectorAll("[data-tabs]").forEach((group) => {
    const buttons = [...group.querySelectorAll("[data-tab]")];
    buttons.forEach((b) =>
      b.addEventListener("click", () => {
        buttons.forEach((x) => {
          const on = x === b;
          x.classList.toggle("active", on);
          document.getElementById(x.dataset.tab)?.classList.toggle("active", on);
        });
      })
    );
  });

  /* ---------- copy buttons ---------- */
  document.querySelectorAll("[data-copy]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const text = document.querySelector(btn.dataset.copy)?.textContent ?? "";
      try { await navigator.clipboard.writeText(text); btn.textContent = "COPIED"; }
      catch { btn.textContent = "PRESS CTRL+C"; }
      setTimeout(() => (btn.textContent = "COPY"), 1600);
    });
  });

  /* ---------- pipeline explorer ---------- */
  const stages = [
    {
      name: "Request", hook: false,
      text: "ASP.NET Core routing receives the call. Nothing special yet: RESTworld builds on the standard host, middleware and DI you already know.",
      file: "HTTP", lang: "sh",
      code: "GET /Post?$filter=state eq 'published'&$orderby=createdAt desc&$top=10\nAccept: application/hal+json; v=2"
    },
    {
      name: "Controller selection", hook: false,
      text: "Route plus optional media-type versioning (Accept: application/hal+json; v=2) select the controller registered for that API version. Deprecated versions are announced in a response header.",
      file: "Program.cs", lang: "cs",
      code: "rw.AddCrudPipeline<BlogDatabase, Author, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1>(\n    new ApiVersion(1, 0), isDeprecated: true);\nrw.AddCrudPipeline<BlogDatabase, Author, AuthorDto, AuthorDto, AuthorDto, AuthorDto, AuthorDto>(\n    new ApiVersion(2, 0));"
    },
    {
      name: "Query parsing", hook: false,
      text: "OData options are translated into LINQ expressions on IQueryable<TQueryDto>. Nothing is filtered in memory: the database does the work.",
      file: "what OData turns into", lang: "cs",
      code: "// $filter=authorId eq 1 and contains(headline,'REST')&$orderby=createdAt desc&$top=10\nposts.Where(p => p.AuthorId == 1 && p.Headline.Contains(\"REST\"))\n     .OrderByDescending(p => p.CreatedAt)\n     .Take(10);"
    },
    {
      name: "Business service", hook: true,
      text: "The generic controller hands over to a service. Derive from CrudServiceBase or ReadServiceBase and override only the hooks you need: change entities in the same transaction as the save, or enrich DTOs with data that is not in the database.",
      file: "PostService.cs", lang: "cs",
      code: "public class PostService\n    : CrudServiceBase<BlogDatabase, Post, PostCreateDto, PostQueryDto, PostListDto, PostGetFullDto, PostUpdateDto>\n{\n    // OnCreatingInternalAsync / OnUpdatingInternalAsync / OnDeletingAsync\n    //   -> same transaction as SaveChanges\n    // OnCreatedInternalAsync / OnGotSingleInternalAsync\n    //   -> add Image, Attachment or statistics to the resulting DTO\n}"
    },
    {
      name: "Authorization (pre)", hook: true,
      text: "Handlers run before the business logic. They can answer 401/403 or attach a row filter. Filtered rows behave as if they did not exist for read, update and delete.",
      file: "BlogpostAuthorizationHandler.cs", lang: "cs",
      code: "// only posts with an even id are visible to this caller\npublic override Task<AuthorizationResult<Post, IGetListRequest<Post, PostQueryDto, PostListDto>>>\n    HandleGetListRequestAsync(AuthorizationResult<Post, IGetListRequest<Post, PostQueryDto, PostListDto>> previous,\n                              CancellationToken ct)\n    => Task.FromResult(previous.WithFilter(posts => posts.Where(p => p.Id % 2 == 0)));"
    },
    {
      name: "Data access", hook: false,
      text: "Entity Framework Core loads (or writes) the entities. Entities derived from ChangeTrackingEntityBase get a rowversion timestamp and audit columns filled for you; a stale timestamp ends in 409 Conflict.",
      file: "Post.cs / BlogDatabase.cs", lang: "cs",
      code: "public class Post : ChangeTrackingEntityBase   // Id, Timestamp, CreatedAt/By, LastChangedAt/By\n{ /* your columns */ }\n\n// optional: SQL Server temporal table -> GET /Post/history?$at=...\nmodelBuilder.Entity<Post>(e => e.ToTable(b => b.IsTemporal()));"
    },
    {
      name: "Mapping", hook: true,
      text: "A Mapperly mapper (generated at compile time) projects entities to DTOs and exposes the mapping as expressions EF Core can translate. Unmapped members are reported by the compiler.",
      file: "BlogMapper.cs", lang: "cs",
      code: "[Mapper]\npublic partial class BlogMapper\n    : CrudMapperlyMapperBase<Blog, BlogCreateDto, BlogQueryDto, BlogGetListDto, BlogGetFullDto, BlogUpdateDto>\n{\n    public override partial IQueryable<BlogQueryDto> MapEntityToQueryQueryable(IQueryable<Blog> entities);\n    public override partial IQueryable<BlogGetListDto> MapQueryToListQueryable(IQueryable<BlogQueryDto> queryDtos);\n    // ...\n}"
    },
    {
      name: "Authorization (post)", hook: true,
      text: "Response handlers inspect or replace what is about to be returned: hide a property per user, swap in a problem, or change the status.",
      file: "BlogpostAuthorizationHandler.cs", lang: "cs",
      code: "public override Task<ServiceResponse<PostGetFullDto>> HandleGetSingleResponseAsync(\n    ServiceResponse<PostGetFullDto> previousResponse, CancellationToken ct)\n{\n    if (previousResponse.ResponseObject?.Id == 42)\n        return Task.FromResult(ServiceResponse.FromProblem<PostGetFullDto>((HttpStatusCode)42, \"This is the answer!\"));\n\n    return Task.FromResult(previousResponse);\n}"
    },
    {
      name: "HAL response building", hook: false,
      text: "The payload is wrapped with links and metadata: self/first/next/last paging links, curies, a delete link that already carries the timestamp, and HAL-FORMS templates for search and edit.",
      file: "application/hal+json", lang: "json",
      code: "\"_links\": {\n  \"self\":  [{ \"href\": \"https://localhost:5432/Post?$top=3\" }],\n  \"next\":  [{ \"href\": \"https://localhost:5432/Post?$skip=3&$top=3\" }],\n  \"last\":  [{ \"href\": \"https://localhost:5432/Post?$skip=165&$top=3\" }],\n  \"new\":   [{ \"href\": \"https://localhost:5432/Post/new\" }]\n}"
    },
    {
      name: "Result", hook: false,
      text: "The media type is negotiated through the Accept header: HAL (application/hal+json), HAL-FORMS (application/prs.hal-forms+json) and, on list and history endpoints, text/csv with the embedded items. Results are cached per user for a short, configurable time.",
      file: "content negotiation", lang: "sh",
      code: "GET /Post/5\nAccept: application/hal+json                 # the resource with links\n\nGET /Post/new\nAccept: application/prs.hal-forms+json       # the form template\n\nGET /Post?$top=3\nAccept: text/csv                             # list and history endpoints only"
    },
  ];

  const stageHost = document.getElementById("stages");
  if (stageHost) {
    const sdNum = document.getElementById("sd-num");
    const sdTitle = document.getElementById("sd-title");
    const sdText = document.getElementById("sd-text");
    const sdFile = document.getElementById("sd-file");
    const sdCode = document.getElementById("sd-code");
    const nodes = stages.map((s, i) => {
      const b = document.createElement("button");
      b.className = "stage" + (s.hook ? " hook" : "");
      b.innerHTML = `<span class="num">${String(i + 1).padStart(2, "0")}</span><span class="name">${s.name}</span><span class="tag">${s.hook ? "your hook" : "built-in"}</span>`;
      stageHost.appendChild(b);
      return b;
    });

    let current = -1, paused = false;
    const show = (i) => {
      current = i;
      nodes.forEach((n, k) => n.classList.toggle("active", k === i));
      const s = stages[i];
      sdNum.textContent = `STAGE ${String(i + 1).padStart(2, "0")} / 10 ${s.hook ? "· EXTENSION POINT" : "· BUILT-IN"}`;
      sdTitle.textContent = s.name;
      sdText.textContent = s.text;
      sdFile.textContent = s.file;
      render(sdCode, s.code, s.lang);
    };
    nodes.forEach((n, i) => {
      n.addEventListener("mouseenter", () => { paused = true; show(i); });
      n.addEventListener("click", () => { paused = true; show(i); });
      n.addEventListener("focus", () => { paused = true; show(i); });
    });
    stageHost.addEventListener("mouseleave", () => { paused = false; });
    show(0);
    if (!matchMedia("(prefers-reduced-motion: reduce)").matches) {
      setInterval(() => { if (!paused && document.visibilityState === "visible") show((current + 1) % stages.length); }, 2600);
    }
  }

  /* ---------- feature grid ---------- */
  const features = [
    ["HAL", "Hypermedia", "Every response carries links, curies and paging. Clients start at the home resource and follow links."],
    ["HAL-FORMS", "Forms from your DTOs", "DataAnnotations (<code>[Required]</code>, <code>[Display]</code>, <code>[DataType]</code>, <code>[Range]</code> ...) become form fields with validation and options."],
    ["OData", "OData query options", "<code>$filter</code>, <code>$orderby</code>, <code>$top</code>, <code>$skip</code> on every list endpoint. Executed in SQL via IQueryable."],
    ["MAPPERLY", "Compile-time mapping", "Source-generated mappers, translatable by EF Core. Legacy AutoMapper pipelines keep working."],
    ["AUTHORISATION", "Resource-based authorization", "Request and response handlers per operation. Return 401/403, filter rows, or change DTOs per user."],
    ["VALIDATION", "Before and after mapping", "Validators for create and update return proper 400 problem details with an errors dictionary."],
    ["VERSIONING", "Media-type versions", "<code>Accept: application/hal+json; v=2</code>. Each version gets its own DTOs, mapper and Swagger document."],
    ["CONCURRENCY", "Optimistic locking", "Rowversion timestamps, <code>If-Match</code> on delete, <code>409 Conflict</code> on stale writes."],
    ["HISTORY", "Temporal tables", "<code>[HasHistory]</code> + SQL Server temporal tables give you <code>/history</code> with <code>$at</code>, <code>$from</code>, <code>$to</code>."],
    ["PATCH", "JSON Patch batches", "Create and update many resources in one atomic request. Any failure rolls the whole batch back."],
    ["CSV", "CSV output", "List and history endpoints support <code>Accept: text/csv</code> in addition to the HAL and HAL-FORMS media types."],
    ["CACHING", "Per-user response cache", "Get, list and history results are cached briefly; writes evict affected entries."],
    ["OBSERVABILITY", "OpenTelemetry", "Traces for ASP.NET Core, HttpClient, EF Core and SqlClient, metrics and logs. OTLP export when an endpoint is configured."],
    ["OPERATIONS", "Health + Aspire", "<code>/health/startup</code>, <code>/live</code>, <code>/ready</code> probes and an Aspire AppHost package for local orchestration."],
    ["OPENAPI", "Swagger per version", "Swagger UI and OpenAPI documents are served out of the box; OData bodies hidden, JSON Patch described."],
    ["MCP", "MCP server", "Opt-in AutoMcp turns controller actions into Model Context Protocol tools."],
    ["TESTING", "RESTworld.Testing", "Build real services against an in-memory database, fake the current user, substitute dependencies."],
    ["ANGULAR", "Angular components", "<code>rw-signal-list</code>, <code>rw-signal-edit</code>, <code>rw-signal-table</code>, <code>rw-signal-form</code> on PrimeNG. The Reactive Forms components (<code>rw-list</code> ...) are legacy but still supported."],
    ["IMAGES", "Upload and crop", "<code>[RestWorldImage]</code> configures the cropper (aspect ratio, size, format); <code>[DataType(Upload)]</code> handles files."],
    ["AGENTS", "AI agent plugin", "17 skills describe the conventions of a RESTworld solution to coding agents."],
  ];
  const grid = document.getElementById("feature-grid");
  if (grid) {
    const category = {
      MAPPERLY: "net", AUTHORISATION: "net", VALIDATION: "net", CONCURRENCY: "net", HISTORY: "net", CACHING: "net", TESTING: "net",
      ANGULAR: "ng", IMAGES: "ng",
      OBSERVABILITY: "", OPERATIONS: "", AGENTS: "",
    };
    grid.innerHTML = features.map(([tag, title, text]) =>
      `<div class="feature ${tag in category ? category[tag] : "web"} reveal"><span class="tagline">${tag}</span><h3>${title}</h3><p>${text}</p></div>`).join("");
    grid.addEventListener("pointermove", (e) => {
      const card = e.target.closest(".feature");
      if (!card) return;
      const r = card.getBoundingClientRect();
      card.style.setProperty("--mx", `${e.clientX - r.left}px`);
      card.style.setProperty("--my", `${e.clientY - r.top}px`);
    });
  }

  /* ---------- reveal on scroll ---------- */
  const io = new IntersectionObserver((entries) => {
    entries.forEach((en) => { if (en.isIntersecting) { en.target.classList.add("in"); io.unobserve(en.target); } });
  }, { threshold: 0.12 });
  document.querySelectorAll(".reveal").forEach((el) => io.observe(el));

  /* ---------- logo: 3D spinning globe (sampled from a land mask) in a rotating gear ---------- */
  const logoHosts = Array.from(document.querySelectorAll("[data-rw-logo]"));
  if (logoHosts.length) {
    const reduceMotion = matchMedia("(prefers-reduced-motion: reduce)").matches;
    const TILT = 0.32, SPIN = (Math.PI * 2) / 22000, LIGHT = [-0.5, 0.62, 0.6];
    const WATER = [8, 144, 176], LAND = [133, 199, 63], RIM = [150, 232, 255];
    const lm = Math.hypot(...LIGHT), L = LIGHT.map((v) => v / lm);
    const hv = [L[0], L[1], L[2] + 1], hm = Math.hypot(...hv), H3 = hv.map((v) => v / hm);
    const smooth = (a, b, x) => { const t = Math.min(1, Math.max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t); };

    class Globe {
      constructor(host, mask, mw, mh) {
        this.host = host; this.mask = mask; this.mw = mw; this.mh = mh; this.rot = 0.26; this.visible = true;
        this.canvas = document.createElement("canvas");
        this.canvas.className = "rw-globe";
        this.ctx = this.canvas.getContext("2d");
        this.fit();
      }
      fit() {
        const n = Math.max(24, Math.round(this.canvas.clientWidth * Math.min(devicePixelRatio || 1, 2)));
        if (n === this.n) return;
        this.n = this.canvas.width = this.canvas.height = n;
        this.img = this.ctx.createImageData(n, n);
        const N = n * n, R = n / 2;
        this.lon = new Float32Array(N); this.row = new Float32Array(N); this.shade = new Float32Array(N);
        this.spec = new Float32Array(N); this.glow = new Float32Array(N); this.cover = new Float32Array(N);
        const sT = Math.sin(TILT), cT = Math.cos(TILT);
        for (let py = 0, i = 0; py < n; py++) {
          for (let px = 0; px < n; px++, i++) {
            const nx = (px + 0.5 - R) / R, ny = -(py + 0.5 - R) / R;
            const r = Math.hypot(nx, ny);
            this.cover[i] = Math.min(1, Math.max(0, (1 - r) * R + 0.5));
            const nz = Math.sqrt(Math.max(0, 1 - Math.min(r, 1) ** 2));
            const y = ny * cT + nz * sT, z = -ny * sT + nz * cT;
            this.lon[i] = Math.atan2(nx, z);
            this.row[i] = Math.min(this.mh - 1.001, Math.max(0, (0.5 - Math.asin(Math.max(-1, Math.min(1, y))) / Math.PI) * this.mh - 0.5));
            const diff = Math.max(0, nx * L[0] + ny * L[1] + nz * L[2]);
            this.shade[i] = 0.8 + 0.34 * diff;
            this.spec[i] = Math.pow(Math.max(0, nx * H3[0] + ny * H3[1] + nz * H3[2]), 38);
            this.glow[i] = 0.4 * Math.pow(1 - nz, 3);
          }
        }
      }
      draw() {
        if (!this.n) return;
        const { mask, mw, mh, lon, row, shade, spec, glow, cover } = this, out = this.img.data, N = this.n * this.n;
        const turn = 1 / (Math.PI * 2);
        for (let i = 0; i < N; i++) {
          const a = cover[i];
          if (a === 0) { out[i * 4 + 3] = 0; continue; }
          let u = (lon[i] - this.rot) * turn + 0.5; u -= Math.floor(u);
          const fx = u * mw - 0.5, x0 = Math.floor(fx), wx = fx - x0;
          const xa = (x0 + mw) % mw, xb = (xa + 1) % mw;
          const y0 = Math.floor(row[i]), wy = row[i] - y0;
          const r0 = y0 * mw, r1 = r0 + mw;
          const m = (mask[r0 + xa] * (1 - wx) + mask[r0 + xb] * wx) * (1 - wy) + (mask[r1 + xa] * (1 - wx) + mask[r1 + xb] * wx) * wy;
          const s = smooth(0.35, 0.65, m), k = shade[i], g = glow[i], hl = spec[i] * (1 - s) * 90;
          for (let c = 0; c < 3; c++) {
            const base = (WATER[c] + (LAND[c] - WATER[c]) * s) * k;
            out[i * 4 + c] = base + (RIM[c] - base) * g + hl;
          }
          out[i * 4 + 3] = a * 255;
        }
        this.ctx.putImageData(this.img, 0, 0);
      }
    }

    const loadImg = (src, cls) => new Promise((res) => {
      const im = new Image(); im.alt = ""; im.className = cls; im.src = src;
      (im.decode ? im.decode() : Promise.resolve()).catch(() => {}).then(() => res(im));
    });
    // 1024x512 equirectangular land mask (Natural Earth 1:50m), run-length encoded as alternating water/land varints.
    // Embedded instead of fetched, so it also works from file:// where reading image pixels is blocked.
    const LAND_RLE = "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";
    const decodeMask = (w, h) => {
      const bin = atob(LAND_RLE), m = new Float32Array(w * h);
      let pos = 0, land = 0;
      for (let i = 0; i < bin.length;) {
        let n = 0, shift = 0, b;
        do { b = bin.charCodeAt(i++); n += (b & 127) * 2 ** shift; shift += 7; } while (b & 128);
        if (land) m.fill(1, pos, pos + n);
        pos += n; land ^= 1;
      }
      return { m, w, h };
    };
    Promise.all([loadImg("assets/logo-gear.svg", "rw-gear"), loadImg("assets/logo-front.svg", "rw-front")]).then(() => {
      const mask = decodeMask(1024, 512);
      const globes = logoHosts.map((host) => {
        const g = new Globe(host, mask.m, mask.w, mask.h);
        host.replaceChildren(
          Object.assign(new Image(), { alt: "", className: "rw-gear", src: "assets/logo-gear.svg" }),
          g.canvas,
          Object.assign(new Image(), { alt: "", className: "rw-front", src: "assets/logo-front.svg" }));
        g.fit(); g.draw();
        return g;
      });
      const vis = new IntersectionObserver((es) => es.forEach((e) => {
        const g = globes.find((x) => x.host === e.target); g.visible = e.isIntersecting; g.host.classList.toggle("paused", !e.isIntersecting);
      }));
      globes.forEach((g) => vis.observe(g.host));
      globes.forEach((g) => new ResizeObserver(() => { g.fit(); g.draw(); }).observe(g.host));
      if (reduceMotion) return;
      let last = performance.now();
      const tick = (now) => {
        const dt = Math.min(100, now - last); last = now;
        globes.forEach((g) => { if (g.visible) { g.rot += dt * SPIN; g.draw(); } });
        requestAnimationFrame(tick);
      };
      requestAnimationFrame(tick);
    }).catch((err) => console.error("logo animation failed", err));
  }
})();
