> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 同步调用 API 参考

> 本文介绍如何通过 OpenAI 兼容模式的 Responses API 同步调用 阿里云百炼应用（ 智能体 、 工作流 ）。适用于需要 即时获取结果 的实时交互场景，可轻松复用现有的 OpenAI 代码库，或快速集成来自 OpenAI 生态的各类工具。

<meta property="og:title" content="同步调用 API 参考" />

<style>\{/\* rkb-api-style:start \*/} \<style>\&#47;\&#42; API sections\&#58; shared markup\&#44; theme\&#45;aware presentation\&#44; no document JavaScript\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;accent\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;primary\&#44; \&#35;1677ff\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;muted\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;text\&#45;secondary\&#44; \&#35;667085\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;border\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;border\&#44; \&#35;e4e7ec\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;surface\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;bg\&#45;secondary\&#44; \&#35;f7f8fa\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;b42318\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;fef3f2\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#58; 14px\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#58; 1\&#46;75\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; calc\&#40;var\&#40;\&#45;\&#45;topbar\&#45;height\&#44; 112px\&#41; \&#43; 16px\&#41;\&#59;   container\&#45;type\&#58; inline\&#45;size\&#59;   container\&#45;name\&#58; rkb\&#45;api\&#59;   margin\&#45;block\&#58; 24px 36px\&#59;   min\&#45;width\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;family\&#58; inherit\&#59; \&#125;  \&#46;rkb\&#45;api\&#44; \&#46;rkb\&#45;api \&#42; \&#123; box\&#45;sizing\&#58; border\&#45;box\&#59; \&#125; \&#46;dark \&#46;rkb\&#45;api\&#44; \&#91;data\&#45;theme\&#61;\&#34;dark\&#34;\&#93; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;fda29b\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;3b1d20\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123;   display\&#58; grid\&#59;   grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1fr\&#41;\&#59;   align\&#45;items\&#58; start\&#59;   gap\&#58; 28px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; min\&#45;width\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; flex\&#45;start\&#59;   gap\&#58; 12px\&#59;   margin\&#58; 0 0 28px\&#59;   padding\&#58; 12px 14px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;method \&#123;   flex\&#58; none\&#59;   padding\&#58; 2px 7px\&#59;   border\&#45;radius\&#58; 4px\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;blue\&#45;bg\&#44; \&#35;eaf3ff\&#41;\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 650\&#59;   line\&#45;height\&#58; 20px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#62; code \&#123;   padding\&#58; 2px 0\&#59;   border\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 13px\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59;   white\&#45;space\&#58; normal\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;group \&#43; \&#46;rkb\&#45;api\&#45;group \&#123; margin\&#45;top\&#58; 32px\&#59; \&#125; \&#47;\&#42; Keep the host\&#39;s heading levels\&#46; Only trim the start of each column\&#47;group\&#59;    empty anchor spans are not content\&#44; and later headings retain their spacing\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41;\&#58;not\&#40;\&#58;is\&#40;h2\&#44; h3\&#41;\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#123;   margin\&#58; 0\&#59;   padding\&#58; 18px 0\&#59;   border\&#45;bottom\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; border\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41; \&#123;   padding\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; baseline\&#59;   flex\&#45;wrap\&#58; wrap\&#59;   gap\&#58; 6px 8px\&#59;   margin\&#58; 0 0 9px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code \&#123;   padding\&#58; 0\&#59;   border\&#58; 0\&#59;   border\&#45;radius\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   white\&#45;space\&#58; normal\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#47;\&#42; Portal inline\&#45;code spacing is unsuitable for standalone field names\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;before\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;after \&#123;   content\&#58; none\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   padding\&#58; 1px 6px\&#59;   border\&#45;radius\&#58; 4px\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 400\&#59;   line\&#45;height\&#58; 1\&#46;65\&#59;   font\&#45;family\&#58; ui\&#45;monospace\&#44; SFMono\&#45;Regular\&#44; Menlo\&#44; Consolas\&#44; monospace\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; p\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ul\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ol \&#123;   margin\&#58; 8px 0\&#59;   color\&#58; inherit\&#59; \&#125; \&#47;\&#42; Include nested descriptions and lists\&#59; leave headings\&#44; badges and code alone\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#58;is\&#40;p\&#44; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; ul\&#44; ol\&#44; li\&#41; \&#123;   font\&#45;size\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#41;\&#59;   line\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93; \&#123; display\&#58; block\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#46;rkb\&#45;api\&#45;meta \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   font\&#45;size\&#58; 13px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#123;   margin\&#58; 16px 0 0 4px\&#59;   padding\&#45;left\&#58; 18px\&#59;   border\&#45;left\&#58; 2px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field \&#123; padding\&#45;block\&#58; 12px\&#59; \&#125; \&#47;\&#42; End each nesting rail at its last field\&#39;s content\&#44; without stacking tail gaps\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; padding\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#62; \&#46;rkb\&#45;api\&#45;description\&#58;last\&#45;child \&#62; \&#58;last\&#45;child \&#123;   margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;example\&#45;title \&#123;   margin\&#58; 0 0 10px\&#59;   padding\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;   align\&#45;self\&#58; start\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#58;is\&#40;\&#46;code\&#45;group\&#44; \&#46;code\&#45;block\&#44; \&#46;tabbed\&#45;codeblock\&#45;box\&#44; \&#46;help\&#45;code\&#45;block\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59;   min\&#45;width\&#58; 0\&#59; \&#125; \&#47;\&#42; A readable fallback before the portal wraps a compiled code block\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre \&#123;   margin\&#58; 0\&#59;   padding\&#58; 16px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   overflow\&#58; auto\&#59;   font\&#45;size\&#58; 13px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#47;\&#42; Budget room for two code panes plus tabs\&#44; headers and spacing\&#46; Scroll only    code content\&#59; native expandable roots retain their own height and overflow\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#46;code\&#45;block\&#45;background\&#91;data\&#45;component\&#45;part\&#61;\&#34;code\&#45;block\&#45;root\&#34;\&#93;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;hidden\&#41;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;auto\&#41; \&#123;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41;\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#58;where\&#40;\&#46;icms\&#45;help\&#45;docs\&#45;content\&#41; \&#46;rkb\&#45;api\&#45;examples pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#47;\&#42; Opt\&#45;in code scrolling on Help Center only\&#46; Keep native expandable heights\&#46; \&#42;\&#47; \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;code\&#45;height\&#44; 400px\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125;  \&#47;\&#42; The portal\&#39;s overflow\&#58;hidden otherwise becomes sticky\&#39;s scrolling ancestor\&#46; \&#42;\&#47; \&#46;markdown\&#45;body\&#58;has\&#40;\&#46;rkb\&#45;api\&#41; \&#123; overflow\&#58; clip\&#59; \&#125; \&#46;markdown\&#45;body \&#46;rkb\&#45;api \&#123; \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; 128px\&#59; \&#125;  \&#47;\&#42; Use available article width\&#44; not the outer browser width\&#46; \&#42;\&#47; \&#64;container rkb\&#45;api \&#40;min\&#45;width\&#58; 720px\&#41; \&#123;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1\&#46;12fr\&#41; minmax\&#40;0\&#44; 1fr\&#41;\&#59; gap\&#58; 36px\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;     position\&#58; sticky\&#59;     top\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41;\&#59;   \&#125; \&#125; \&#47;\&#42; Keep wide example groups sticky even when content extends below the viewport\&#46; \&#42;\&#47; \&#64;media print \&#123;   \&#46;rkb\&#45;api \&#123; container\&#45;type\&#58; normal\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; display\&#58; block\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; position\&#58; static\&#59; max\&#45;height\&#58; none\&#59; overflow\&#58; visible\&#59; \&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#58; none \&#33;important\&#59; \&#125;   \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123; max\&#45;height\&#58; none \&#33;important\&#59; overflow\&#58; visible\&#59; \&#125; \&#125;\</style> \{/\* rkb-api-style:end \*/}  /\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)):not(:is(h2, h3)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

<strong>相关参考</strong>

- <strong>异步调用</strong>：对于<strong>耗时较长</strong>的任务（如生成报告、多步骤工具调用），为避免请求超时，请参阅[异步调用 API 参考](/zh/model-studio/asynchronous-call-api-reference)。
- <strong>DashScope API</strong>：如需获取更全面的功能与更高的性能，请参阅[工作流与旧版智能体应用 API应用 DashScope API 参考](/zh/model-studio/agent-and-workflow-application-api-reference)。

<Tip>
  本文档仅适用于华北2（北京）地域。
</Tip>

## 前提条件 <span id="bcad59b409rk8" />

- 已[获取 API Key](/zh/model-studio/get-api-key)并[配置API Key到环境变量](/zh/model-studio/configure-api-key-through-environment-variables)。
- 已创建[阿里云百炼应用](/zh/model-studio/flow-agent-introduction)，并已获取应用ID：在[应用管理](https://bailian.console.aliyun.com/?tab=app#/app-center)页面的应用卡片上复制其ID。
- 如果通过SDK调用，还需要[安装OpenAI Python SDK](/zh/model-studio/install-sdk)。

使用SDK调用时需配置的`base_url`：`https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1`

使用HTTP方式调用时需配置的`Endpoint`：`POST https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1/responses`

<Note>
  请将 `{APP_ID}` 替换为实际的应用ID。
</Note>

<div className="rkb-api">
  <table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
    <colgroup>
      <col style={{ width: "50%" }} />

      <col style={{ width: "50%" }} />
    </colgroup>

    <tbody>
      <tr>
        <td style={{ verticalAlign: "top" }}>
          ### 请求体 <span id="bf3821567es4j" />

          <strong>app\_id</strong> *string*<strong>（必选）</strong>

          应用的标识。

          在[应用管理](https://bailian.console.aliyun.com/#/app-center)页面的应用卡片上获取应用ID。

          > 通过 HTTP 调用时，请将实际的应用ID放入 URL 中，替换`APP_ID`。

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">string / array</span><span className="rkb-api-required">必填</span></div>

            请求的核心输入内容。可以是一个简单的字符串，也可以是一个包含多轮对话历史的消息数组。

            - <strong>简单字符串</strong>: 用于单轮文本对话，例如 `"你好"`。
            - <strong>消息数组 (Messages)</strong>： 用于多轮对话或包含多媒体（如图片、文件）的输入。数组中的每个元素都是一个消息对象。

              <Note>
                基于`pre_response_id`或`conversation_id`的上下文功能将在<strong>后续支持</strong>。目前请在每次请求时传递完整的对话历史。
              </Note>

              <Accordion title="消息类型" defaultOpen>
                <strong>System Message</strong>`object`（可选）

                系统消息，用于设定大模型的角色、语气、任务目标或约束条件等。一般放在`messages`数组的第一位。

                <Accordion title="属性">
                  <strong>content</strong>`string`<strong>（必选）</strong>

                  消息内容。

                  <strong>role</strong>`string`<strong>（必选）</strong>

                  固定为`system`。
                </Accordion>

                <strong>User Message</strong>`object`<strong>（必选）</strong>

                用户消息，用于向模型传递问题、指令或上下文等。

                <Accordion title="属性" defaultOpen>
                  <strong>content</strong>`string 或 array`<strong>（必选）</strong>

                  消息内容。

                  - <strong>纯文本输入</strong>: `content` 为字符串，例如 `"你好"`。
                  - <strong>多模态输入</strong>: `content` 为一个数组，包含文本、图片或文件对象。

                    <Accordion title="子属性" defaultOpen>
                      <strong>文本</strong>

                      <strong>type</strong> `string` <strong>（必选）</strong>

                      固定为 `input_text`。

                      <strong>text</strong> `string`<strong>（必选）</strong>

                      文本内容。

                      <strong>图像</strong>

                      <strong>type</strong> `string` <strong>（必选）</strong>

                      固定为 `input_image`。

                      <strong>image\_url</strong> `string`<strong>（必选）</strong>

                      图片的 URL。

                      <strong>文件</strong>

                      仅<strong>智能体应用</strong>支持文件传入。

                      <strong>type</strong> `string` <strong>（必选）</strong>

                      固定为 `input_file`。

                      <strong>file\_url</strong> `string`<strong>（必选）</strong>

                      文件的URL。
                    </Accordion>

                  <strong>role</strong>`string`<strong>（必选）</strong>

                  固定为`user`。
                </Accordion>

                <strong>Assistant Message</strong> `object`（可选）

                模型对用户消息的回复。

                <Accordion title="属性">
                  <strong>content</strong>`string`（可选）

                  消息内容。

                  <strong>role</strong>`string`<strong>（必选）</strong>

                  固定为`assistant`。
                </Accordion>
              </Accordion>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>stream</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

            是否流式输出回复。

            - false（默认值）：模型生成完所有内容后一次性返回结果。
            - true：边生成边输出，即每生成一部分内容就立即输出一个片段（chunk）。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>background</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

            是否以异步方式执行任务。

            <Note>
              异步调用暂不支持流式输出。
            </Note>

            - `false`（默认值）：同步。API将保持连接直到任务完成。
            - `true`：异步。API将立即返回一个任务ID，可通过查询接口来获取结果。
          </div>
        </td>

        <td style={{ verticalAlign: "top" }}>
          <Tabs>
            <Tab title="文本输入">
              <strong>单轮对话</strong>

              <CodeGroup dropdown>
                ```python
                from openai import OpenAI
                import os

                # 若没有配置环境变量，可用百炼API Key将下行替换为：api_key="sk-xxx"。但不建议在生产环境中直接将API Key硬编码到代码中，以减少API Key泄露风险。
                api_key=os.getenv("DASHSCOPE_API_KEY")
                app_id='APP_ID' # 替换为实际的应用 ID
                base_url = f'https://dashscope.aliyuncs.com/api/v2/apps/agent/{app_id}/compatible-mode/v1/'

                client = OpenAI(
                    api_key = api_key,
                    base_url = base_url
                )

                response = client.responses.create(
                   input="你是谁？",
                )

                print(response.model_dump_json(indent=2))
                ```

                ```bash
                curl --location "https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1/responses" \
                --header 'Content-Type: application/json' \
                --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
                --data '{
                    "input": [
                        {
                            "type": "message",
                            "role": "user",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "你是谁？"
                                }
                            ]
                        }
                    ]
                }'
                ```
              </CodeGroup>

              <strong>多轮对话</strong>

              将包含完整历史消息的消息对象数组传递给`input` 参数。

              <CodeGroup dropdown>
                ```python
                from openai import OpenAI
                import os

                # 若没有配置环境变量，可用百炼API Key将下行替换为：api_key="sk-xxx"。但不建议在生产环境中直接将API Key硬编码到代码中，以减少API Key泄露风险。
                api_key=os.getenv("DASHSCOPE_API_KEY")
                app_id='APP_ID' # 替换为实际的应用 ID
                base_url = f'https://dashscope.aliyuncs.com/api/v2/apps/agent/{app_id}/compatible-mode/v1/'

                # 初始化客户端
                client = OpenAI(
                    api_key=api_key,
                    base_url=base_url
                )

                messages = [
                    {"role": "user", "content": "你是谁？"},
                    {"role": "assistant", "content": "我是一个AI助手，可以帮助你解答问题、提供信息和协助完成各种任务。"},
                    {"role": "user", "content": "你能做什么？"}
                ]
                response = client.responses.create(
                    input=messages
                )

                # 打印完整的响应JSON对象
                print(response.model_dump_json(indent=2))
                ```

                ```bash expandable
                curl --location "https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1/responses" \
                --header 'Content-Type: application/json' \
                --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
                --data '{
                    "input": [
                        {
                            "type": "message",
                            "role": "user",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "你是谁？"
                                }
                            ]
                        },
                        {
                            "type": "message",
                            "role": "assistant",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "我是一个AI助手，可以帮助你解答问题、提供信息和协助完成各种任务。"
                                }
                            ]
                        },
                        {
                            "type": "message",
                            "role": "user",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "你能做什么？"
                                }
                            ]
                        }
                    ]
                }'
                ```
              </CodeGroup>
            </Tab>

            <Tab title="流式输出">
              在请求体中设置`stream`为`true`，以流式方式获取响应，实现实时展示生成内容的效果。

              <strong>应用配置：</strong>若应用类型为<strong>工作流</strong>，需在<strong>结束节点</strong>或<strong>流程输出节点</strong>中启用<strong>流式输出</strong>开关，并重新<strong>发布</strong>应用。

              <CodeGroup dropdown>
                ```python expandable
                from openai import OpenAI
                import os

                # 若没有配置环境变量，可用百炼API Key将下行替换为：api_key="sk-xxx"。但不建议在生产环境中直接将API Key硬编码到代码中，以减少API Key泄露风险。
                api_key=os.getenv("DASHSCOPE_API_KEY")
                app_id='APP_ID' # 替换为实际的应用 ID
                base_url = f'https://dashscope.aliyuncs.com/api/v2/apps/agent/{app_id}/compatible-mode/v1/'

                # 初始化客户端
                client = OpenAI(
                    api_key=api_key,
                    base_url=base_url
                )

                messages = [
                    {"role": "user", "content": "你是谁？"},
                    {"role": "assistant", "content": "我是一个AI助手，可以帮助你解答问题、提供信息和协助完成各种任务。"},
                    {"role": "user", "content": "你能做什么？"}
                ]
                # 设置 stream=True 来发起流式请求
                stream = client.responses.create(
                    input=messages,
                    stream=True,
                )

                # 遍历并处理事件流
                for chunk in stream:
                    # 只输出文字内容
                    if hasattr(chunk, 'delta') and chunk.delta:
                        print(chunk.delta, end='', flush=True)
                ```

                ```bash expandable
                curl --location "https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1/responses" \
                    --header 'Content-Type: application/json' \
                    --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
                    --data '{
                         "input": [
                             {
                                 "type": "message",
                                 "role": "user",
                                 "content": [
                                     {
                                         "type": "input_text",
                                         "text": "你是谁？"
                                     }
                                 ]
                             },
                             {
                                 "type": "message",
                                 "role": "assistant",
                                 "content": [
                                     {
                                         "type": "input_text",
                                         "text": "我是一个AI助手，可以帮助你解答问题、提供信息和协助完成各种任务。"
                                     }
                                 ]
                             },
                             {
                                 "type": "message",
                                 "role": "user",
                                 "content": [
                                     {
                                         "type": "input_text",
                                         "text": "用不少于100字介绍一下你自己"
                                     }
                                 ]
                             }
                         ],
                         "stream": true
                     }'
                ```
              </CodeGroup>
            </Tab>

            <Tab title="图像输入">
              在 `content` 数组中包含 `image_url` 对象，向模型提供图像的 URL，模型基于图像内容进行问答。

              <strong>智能体应用</strong>配置：需选用[通义千问VL系列模型](/zh/model-studio/vision)，并将文件处理方式选为<strong>自定义处理</strong>，然后重新<strong>发布</strong>应用。

              <strong>工作流应用</strong>配置：需选用[通义千问VL系列模型](/zh/model-studio/vision)，并将模型节点的模型入参变量填为`imageList`，然后重新<strong>发布</strong>应用。

              <CodeGroup dropdown>
                ```python expandable
                from openai import OpenAI
                import os

                # 若没有配置环境变量，可用百炼API Key将下行替换为：api_key="sk-xxx"。但不建议在生产环境中直接将API Key硬编码到代码中，以减少API Key泄露风险。
                api_key=os.getenv("DASHSCOPE_API_KEY")
                app_id='APP_ID' # 替换为实际的应用 ID
                base_url = f'https://dashscope.aliyuncs.com/api/v2/apps/agent/{app_id}/compatible-mode/v1/'

                # 初始化客户端
                client = OpenAI(
                    api_key=api_key,
                    base_url=base_url
                )

                response = client.responses.create(
                    input=[
                        {
                            "role": "user",
                            "content": [
                                { "type": "input_text", "text": "这是什么" },
                                {
                                    "type": "input_image",
                                    "image_url": "https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg"
                                }
                            ]
                        }
                    ]
                )

                # 打印完整的响应JSON对象
                print(response.model_dump_json(indent=2))
                ```

                ```bash
                curl --location "https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1/responses" \
                --header 'Content-Type: application/json' \
                --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
                --data '{
                    "input": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "这是什么"
                                },
                                {
                                    "type": "input_image",
                                    "image_url": "https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg"
                                }
                            ]
                        }
                    ]
                }'
                ```
              </CodeGroup>
            </Tab>

            <Tab title="文件输入">
              在 `content` 数组中包含 `input_file` 对象，向模型提供文件的 URL，模型基于文件中的内容进行问答。

              仅<strong>智能体应用</strong>支持，应用内的文件处理方式需选择<strong>全文引用</strong>或<strong>切片检索</strong>。

              相关文档：[文件问答](/zh/model-studio/file-q-a)。

              <CodeGroup dropdown>
                ```python expandable
                from openai import OpenAI
                import os

                # 若没有配置环境变量，可用百炼API Key将下行替换为：api_key="sk-xxx"。但不建议在生产环境中直接将API Key硬编码到代码中，以减少API Key泄露风险。
                api_key=os.getenv("DASHSCOPE_API_KEY")
                app_id='APP_ID' # 替换为实际的应用 ID
                base_url = f'https://dashscope.aliyuncs.com/api/v2/apps/agent/{app_id}/compatible-mode/v1/'

                # 初始化客户端
                client = OpenAI(
                    api_key=api_key,
                    base_url=base_url
                )

                response = client.responses.create(
                    input=[
                        {
                            "role": "user",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "总结这个文件的内容。"
                                },
                                {
                                    "type": "input_file",
                                    "file_url": "https://dashscope.oss-cn-beijing.aliyuncs.com/audios/welcome.mp3"
                                }
                            ]
                        }
                    ]
                )

                # 打印完整的响应JSON对象
                print(response.model_dump_json(indent=2))
                ```

                ```bash
                # 请将 {APP_ID} 替换为实际的应用ID
                curl --location "https://dashscope.aliyuncs.com/api/v2/apps/agent/{APP_ID}/compatible-mode/v1/responses" \
                --header 'Content-Type: application/json' \
                --header "Authorization: Bearer ${DASHSCOPE_API_KEY}" \
                --data '{
                    "input": [
                        {
                            "role": "user",
                            "content": [
                                {
                                    "type": "input_text",
                                    "text": "总结这个文件的内容。"
                                },
                                {
                                    "type": "input_file",
                                    "file_url": "https://dashscope.oss-cn-beijing.aliyuncs.com/audios/welcome.mp3"
                                }
                            ]
                        }
                    ]
                }'
                ```
              </CodeGroup>
            </Tab>
          </Tabs>
        </td>
      </tr>
    </tbody>
  </table>
</div>

<div className="rkb-api">
  <table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
    <colgroup>
      <col style={{ width: "50%" }} />

      <col style={{ width: "50%" }} />
    </colgroup>

    <tbody>
      <tr>
        <td style={{ verticalAlign: "top" }}>
          ### 响应对象（非流式输出） <span id="aa1c81920140j" />

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

            <p className="rkb-api-meta"><br />本次请求的唯一标识符（ID），可用于日志记录和问题追踪。</p>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

            对象类型，对于本API，其值固定为 `response`。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

            <p className="rkb-api-meta"><br />响应创建时间的Unix时间戳（以秒为单位）。</p>
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

            整个响应任务的最终状态。`completed` 表示任务已成功结束。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">array</span></div>

            <p className="rkb-api-meta"><br />一个数组，包含了模型生成的所有输出内容。</p>

            <Accordion title="子属性" defaultOpen>
              <strong>output</strong> <strong>message</strong>`object`

              包含了模型输出内容的消息对象。

              <Accordion title="子属性" defaultOpen>
                <strong>content</strong> `array`<br />消息的核心内容数组，包含多种类型的内容块（如文本、代码、图片等）。

                <Accordion title="子属性" defaultOpen>
                  <strong>text</strong> `string`<br />模型实际生成的文本回复。

                  <strong>type</strong> `string`<br />内容块的类型。`output_text` 表示这是一个输出的文本块。
                </Accordion>

                <strong>id</strong> `string`<br />此条输出消息的唯一ID。

                <strong>role</strong> `string`<br />消息的角色。`assistant` 表示这条消息是由AI助手生成的。

                <strong>status</strong> `string`<br /> 表示该条消息的生成状态。`completed` 表示该条消息已成功生成。

                <strong>type</strong> `string`<br />`output`数组中元素的类型。`message` 表示这是一个消息对象。
              </Accordion>
            </Accordion>
          </div>
        </td>

        <td style={{ verticalAlign: "top" }}>
          ```json expandable
          {
              "created_at": 1758624774,
              "id": "ce65e29a-3d14-4b21-a5c0-ac601f3af888",
              "model": "",
              "object": "response",
              "output": [
                  {
                      "content": [
                          {
                              "annotations": [
                              ],
                              "text": "我可以帮助你做很多事情，包括但不限于：\n\n1. **回答问题**：无论是科学、历史、文化、技术等领域的知识，我都可以尽力为你提供准确的信息。\n2. **写作帮助**：我可以帮你写文章、邮件、报告、故事、诗歌等，也可以进行润色和修改。\n3. **语言翻译**：我可以将文本从一种语言翻译成另一种语言。\n4. **学习辅导**：我可以帮助你理解复杂的概念，解答数学题、物理题等学科问题。\n5. **编程帮助**：我可以协助你编写代码、调试程序、解释算法等。\n6. **提供建议**：在生活、工作、学习等方面，我可以提供一些实用的建议和思路。\n7. **娱乐互动**：我可以讲笑话、玩文字游戏可以将进行简单的聊天互动。\n\n如果你有任何具体的需求或问题，随时告诉我，我会尽力帮助你！",
                              "type": "output_text"
                          }
                      ],
                      "id": "msg_f25e8129-a130-447c-8e03-3f2b148c4e1d",
                      "role": "assistant",
                      "status": "completed",
                      "type": "message"
                  }
              ],
              "parallel_tool_calls": false,
              "status": "completed",
              "tool_choice": "auto",
              "tools": [
              ]
          }
          ```
        </td>
      </tr>
    </tbody>
  </table>
</div>

<div className="rkb-api">
  <table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
    <colgroup>
      <col style={{ width: "50%" }} />

      <col style={{ width: "50%" }} />
    </colgroup>

    <tbody>
      <tr>
        <td style={{ verticalAlign: "top" }}>
          ### 响应对象（流式输出） <span id="13ebf1c527c8d" />

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

            事件的消息ID。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

            错误码，调用成功时为空值。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

            表示错误详细信息，请求成功则忽略。
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>event</code><span className="rkb-api-type">string</span></div>

            事件类型，表示当前响应的状态。

            <Accordion title="事件通用数据" defaultOpen>
              <strong>sequence\_number</strong> `integer`

              事件的序列号，从0开始递增。

              <strong>type</strong> `string`

              事件类型，与`event`内容相同。
            </Accordion>

            <Accordion title="事件类型详解" defaultOpen>
              <Accordion title="整体响应生命周期事件" defaultOpen>
                <strong>response.created</strong>: 表示响应已创建。

                <strong>response.in\_progress</strong>: 表示响应处理中。

                <strong>response.completed</strong>: 响应完成。

                <Accordion title="通用数据" defaultOpen>
                  <strong>response</strong>`object`

                  响应对象，包含响应的详细信息*。*

                  <Accordion title="子属性">
                    <strong>id</strong> `string`

                    响应的唯一标识符。

                    <strong>status</strong>`string`

                    响应的最终状态。

                    <strong>object</strong>`string`

                    对象类型<strong>。</strong>固定值为 `"response"`。

                    <strong>created\_at</strong>`integer`<br />响应创建时间的Unix时间戳（以秒为单位）。

                    <strong>output</strong> `array`<br />输出内容列表。

                    <Accordion title="子属性">
                      <strong>output</strong> <strong>message</strong>`object`

                      包含了模型输出内容的消息对象。

                      <Accordion title="子属性">
                        <strong>id</strong>`string`

                        输出项的唯一标识符。

                        <strong>type</strong> `string`

                        输出项的类型。

                        - `"reasoning"`: 模型的思考过程。
                        - `"message"`: 最终回复。

                        <strong>role</strong> `string`

                        消息的角色。

                        <strong>content</strong>`array`

                        输出内容部分的列表。

                        <Accordion title="子属性">
                          <strong>type</strong> `string`

                          内容部分的类型。例如 `"output_text"` 表示这是一个文本部分。

                          <strong>text</strong>`string`

                          文本内容。

                          <strong>annotations</strong>`array`

                          注解列表。
                        </Accordion>

                        <strong>status</strong>`string`

                        响应的当前状态。
                      </Accordion>
                    </Accordion>
                  </Accordion>
                </Accordion>
              </Accordion>

              <Accordion title="内容构建事件" defaultOpen>
                <strong>response.output\_item.added</strong>: 表示输出项已添加。

                <Accordion title="子属性">
                  <strong>output\_index</strong>`integer`

                  `item` 在 `output` 数组中的索引。

                  <strong>item</strong>`object`

                  新增的输出项对象。

                  <Accordion title="子属性">
                    <strong>output</strong> <strong>message</strong>`object`

                    包含了模型输出内容的消息对象。

                    <Accordion title="子属性">
                      <strong>id</strong>`string`

                      输出项的唯一标识符。

                      <strong>type</strong> `string`

                      输出项的类型。

                      - `"reasoning"`: 模型的思考过程。
                      - `"message"`: 最终回复。

                      <strong>role</strong> `string`

                      消息的角色。

                      <strong>content</strong>`array`

                      内容部分列表。

                      <strong>status</strong>`string`

                      响应的当前状态。
                    </Accordion>
                  </Accordion>
                </Accordion>

                <strong>response.output\_item.done</strong>: 输出项完成。

                <Accordion title="子属性">
                  <strong>output\_index</strong>`integer`

                  已完成的 `item` 在 `output` 数组中的索引。

                  <strong>item</strong>`object`

                  完整的输出项对象。

                  <Accordion title="子属性">
                    <strong>id</strong>`string`

                    输出项的唯一标识符。

                    <strong>type</strong> `string`

                    输出项的类型。

                    - `"reasoning"`: 模型的思考过程。
                    - `"message"`: 最终回复。

                    <strong>role</strong> `string`

                    消息的角色。

                    <strong>content</strong>`array`

                    输出内容部分的列表。

                    <Accordion title="子属性">
                      <strong>type</strong> `string`

                      内容部分的类型。例如 `"output_text"` 表示这是一个文本部分。

                      <strong>text</strong>`string`

                      文本内容。

                      <strong>annotations</strong>`array`

                      注解列表。
                    </Accordion>

                    <strong>status</strong>`string`

                    响应的当前状态。
                  </Accordion>
                </Accordion>

                <strong>response.content\_part.added</strong>: 表示在一个输出项（如一条消息）中，新生成了一个内容块（如文本、图片等）。

                <Accordion title="子属性">
                  <strong>output\_index</strong>`integer`

                  关联的 `response.output` 数组索引。

                  <strong>content\_index</strong>`integer`

                  关联的 `item.content` 数组索引。

                  <strong>item\_id</strong>`string`

                  关联的输出项ID。

                  <strong>part</strong>`object`

                  新添加的内容部分对象。

                  <Accordion title="子属性">
                    <strong>type</strong> `string`

                    内容部分的类型。例如 `"output_text"` 表示这是一个文本部分。

                    <strong>text</strong> `string`

                    文本内容。

                    <strong>annotations</strong>`array`

                    注解列表。
                  </Accordion>
                </Accordion>

                <strong>response.content\_part.done</strong>: 内容部分完成。

                <Accordion title="子属性">
                  <strong>output\_index</strong>`integer`

                  关联的 `response.output` 数组索引。

                  <strong>content\_index</strong>`integer`

                  关联的 `item.content` 数组索引。

                  <strong>item\_id</strong>`string`

                  关联的输出项ID。

                  <strong>part</strong>`object`

                  新添加的内容部分对象。

                  <Accordion title="子属性">
                    <strong>type</strong> `string`

                    内容部分的类型。例如 `"output_text"` 表示这是一个文本部分。

                    <strong>text</strong> `string`

                    文本内容。

                    <strong>annotations</strong>`array`

                    注解列表。
                  </Accordion>
                </Accordion>
              </Accordion>

              <Accordion title="文本流事件" defaultOpen>
                <strong>response.output\_text.delta</strong>：输出内容的文本增量。

                <Accordion title="子属性">
                  <strong>delta</strong> `string`

                  输出文本的增量片段。

                  <strong>output\_index</strong>`integer`

                  关联的 `response.output` 数组索引。

                  <strong>content\_index</strong>`integer`

                  关联的 `item.content` 数组索引。

                  <strong>item\_id</strong>`string`

                  关联的输出项ID。
                </Accordion>

                <strong>response.output\_text.done</strong>: 输出文本完成。

                <Accordion title="子属性">
                  <strong>text</strong> `String`

                  完整的输出文本内容。

                  <strong>output\_index</strong>`integer`

                  关联的 `response.output` 数组索引。

                  <strong>content\_index</strong>`integer`

                  关联的 `item.content` 数组索引。

                  <strong>item\_id</strong>`string`

                  关联的输出项ID。
                </Accordion>

                <strong>response.reasoning\_text.delta</strong>：思考过程的文本增量。

                <Accordion title="子属性">
                  <strong>delta</strong> `string`

                  思考文本的增量片段。

                  <strong>output\_index</strong>`integer`

                  关联的 `response.output` 数组索引。

                  <strong>content\_index</strong>`integer`

                  关联的 `item.content` 数组索引。

                  <strong>item\_id</strong>`string`

                  关联的输出项ID。
                </Accordion>

                <strong>response.reasoning\_text.done</strong>：思考过程的流式输出已全部结束。

                <Accordion title="子属性">
                  <strong>text</strong> `String`

                  完整的思考过程。

                  <strong>output\_index</strong>`integer`

                  关联的 `response.output` 数组索引。

                  <strong>content\_index</strong>`integer`

                  关联的 `item.content` 数组索引。

                  <strong>item\_id</strong>`string`

                  关联的输出项ID。
                </Accordion>
              </Accordion>
            </Accordion>
          </div>
        </td>

        <td style={{ verticalAlign: "top" }}>
          ```json expandable
          id:1 | event:response.created | :HTTP_STATUS/200 | data:{"sequence_number":0,"type":"response.created","response":{"output":[],"parallel_tool_calls":false,"created_at":1760076609,"tool_choice":"auto","model":"","id":"508f1306-3760-49da-9e43-380fd952c297","tools":[],"object":"response","status":"queued"}}
          id:2 | event:response.in_progress | :HTTP_STATUS/200 | data:{"sequence_number":1,"type":"response.in_progress","response":{"output":[],"parallel_tool_calls":false,"created_at":1760076609,"tool_choice":"auto","model":"","id":"508f1306-3760-49da-9e43-380fd952c297","tools":[],"object":"response","status":"in_progress"}}
          id:3 | event:response.output_item.added | :HTTP_STATUS/200 | data:{"sequence_number":2,"item":{"id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","role":"assistant","type":"message","content":[],"status":"in_progress"},"output_index":0,"type":"response.output_item.added"}
          id:4 | event:response.content_part.added | :HTTP_STATUS/200 | data:{"sequence_number":3,"output_index":0,"type":"response.content_part.added","content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","part":{"type":"output_text","annotations":[],"text":""}}
          id:5 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":4,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"你好","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:6 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":5,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"！我是通","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:7 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":6,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"义千问","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:8 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":7,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"（Qwen","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:9 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":8,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"），由阿里云研发的","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:10 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":9,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"超大规模语言模型。我","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:11 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":10,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"能够回答问题、创作文字","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:12 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":11,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"，比如写故事、写","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:13 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":12,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"公文、写邮件、","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:14 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":13,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"写剧本、逻辑推理、","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:15 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":14,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"编程等等，还能表达观点","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:16 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":15,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"，玩游戏等。我支持","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:17 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":16,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"多种语言，包括但不限于","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:18 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":17,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"中文、英文、德语","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:19 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":18,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"、法语、西班牙语","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:20 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":19,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"等，满足国际","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:21 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":20,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"化的使用需求。我","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:22 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":21,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"擅长处理各种任务","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:23 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":22,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"，无论是专业领域的","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:24 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":23,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"知识问答，还是","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:25 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":24,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"日常生活中的问题咨询","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:26 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":25,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"，我都会尽力提供帮助","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:27 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":26,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"。我的目标是成为","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:28 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":27,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"你最可靠的智能","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:29 | event:response.output_text.delta | :HTTP_STATUS/200 | data:{"sequence_number":28,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","delta":"伙伴！","output_index":0,"type":"response.output_text.delta","logprobs":[]}
          id:30 | event:response.output_text.done | :HTTP_STATUS/200 | data:{"sequence_number":29,"content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","text":"你好！我是通义千问（Qwen），由阿里云研发的超大规模语言模型。我能够回答问题、创作文字，比如写故事、写公文、写邮件、写剧本、逻辑推理、编程等等，还能表达观点，玩游戏等。我支持多种语言，包括但不限于中文、英文、德语、法语、西班牙语等，满足国际化的使用需求。我擅长处理各种任务，无论是专业领域的知识问答，还是日常生活中的问题咨询，我都会尽力提供帮助。我的目标是成为你最可靠的智能伙伴！","output_index":0,"type":"response.output_text.done","logprobs":[]}
          id:31 | event:response.content_part.done | :HTTP_STATUS/200 | data:{"sequence_number":30,"output_index":0,"type":"response.content_part.done","content_index":0,"item_id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","part":{"type":"output_text","annotations":[],"text":"你好！我是通义千问（Qwen），由阿里云研发的超大规模语言模型。我能够回答问题、创作文字，比如写故事、写公文、写邮件、写剧本、逻辑推理、编程等等，还能表达观点，玩游戏等。我支持多种语言，包括但不限于中文、英文、德语、法语、西班牙语等，满足国际化的使用需求。我擅长处理各种任务，无论是专业领域的知识问答，还是日常生活中的问题咨询，我都会尽力提供帮助。我的目标是成为你最可靠的智能伙伴！"}}
          id:32 | event:response.output_item.done | :HTTP_STATUS/200 | data:{"sequence_number":31,"item":{"id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","role":"assistant","type":"message","content":[{"type":"output_text","annotations":[],"text":"你好！我是通义千问（Qwen），由阿里云研发的超大规模语言模型。我能够回答问题、创作文字，比如写故事、写公文、写邮件、写剧本、逻辑推理、编程等等，还能表达观点，玩游戏等。我支持多种语言，包括但不限于中文、英文、德语、法语、西班牙语等，满足国际化的使用需求。我擅长处理各种任务，无论是专业领域的知识问答，还是日常生活中的问题咨询，我都会尽力提供帮助。我的目标是成为你最可靠的智能伙伴！"}],"status":"completed"},"output_index":0,"type":"response.output_item.done"}
          id:33 | event:response.completed | :HTTP_STATUS/200 | data:{"sequence_number":32,"type":"response.completed","response":{"output":[{"id":"msg_8087bfdd-ba53-45db-b309-6a3b92ca4f3e","role":"assistant","type":"message","content":[{"type":"output_text","annotations":[],"text":"你好！我是通义千问（Qwen），由阿里云研发的超大规模语言模型。我能够回答问题、创作文字，比如写故事、写公文、写邮件、写剧本、逻辑推理、编程等等，还能表达观点，玩游戏等。我支持多种语言，包括但不限于中文、英文、德语、法语、西班牙语等，满足国际化的使用需求。我擅长处理各种任务，无论是专业领域的知识问答，还是日常生活中的问题咨询，我都会尽力提供帮助。我的目标是成为你最可靠的智能伙伴！"}],"status":"completed"}],"parallel_tool_calls":false,"created_at":1760076609,"tool_choice":"auto","model":"","id":"508f1306-3760-49da-9e43-380fd952c297","tools":[],"object":"response","status":"completed"}}
          ```
        </td>
      </tr>
    </tbody>
  </table>
</div>

## 常见问题 <span id="ee8d61ccf2yyp" />

1. <strong>如何传递多轮对话的上下文？</strong>

   需要在客户端维护完整的对话历史，并在每次请求时将所有历史消息完整地放在`input`数组中传递给API。

   基于`pre_response_id`或`conversation_id`的上下文功能将在<strong>后续支持</strong>。
2. <strong>为什么响应示例中的某些字段未在本文说明？</strong>

   如果使用OpenAI的官方SDK，它可能会根据其自身的模型结构打印出一些额外的字段（通常为`null`）。这些字段是OpenAI协议本身定义的，我们的服务当前不支持，所以它们为空值。只需关注本文档中描述的字段即可。

## 错误码 <span id="1f1a8d78e3wck" />

如果应用调用失败并返回报错信息，请参阅[错误码](/zh/model-studio/error-code)解决。
