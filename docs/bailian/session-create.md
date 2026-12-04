> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Session

> 创建一个会话实例：绑定智能体与运行环境。会话创建时拍摄智能体当时最新版本的完整快照，支持会话级智能体配置覆盖与 MCP 请求头。

<meta property="og:title" content="创建 Session" />

<style>\{/\* rkb-api-style:start \*/} \<style>\&#47;\&#42; API sections\&#58; shared markup\&#44; theme\&#45;aware presentation\&#44; no document JavaScript\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;accent\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;primary\&#44; \&#35;1677ff\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;muted\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;text\&#45;secondary\&#44; \&#35;667085\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;border\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;border\&#44; \&#35;e4e7ec\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;surface\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;bg\&#45;secondary\&#44; \&#35;f7f8fa\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;b42318\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;fef3f2\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#58; 14px\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#58; 1\&#46;75\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; calc\&#40;var\&#40;\&#45;\&#45;topbar\&#45;height\&#44; 112px\&#41; \&#43; 16px\&#41;\&#59;   container\&#45;type\&#58; inline\&#45;size\&#59;   container\&#45;name\&#58; rkb\&#45;api\&#59;   margin\&#45;block\&#58; 24px 36px\&#59;   min\&#45;width\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;family\&#58; inherit\&#59; \&#125;  \&#46;rkb\&#45;api\&#44; \&#46;rkb\&#45;api \&#42; \&#123; box\&#45;sizing\&#58; border\&#45;box\&#59; \&#125; \&#46;dark \&#46;rkb\&#45;api\&#44; \&#91;data\&#45;theme\&#61;\&#34;dark\&#34;\&#93; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;fda29b\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;3b1d20\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123;   display\&#58; grid\&#59;   grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1fr\&#41;\&#59;   align\&#45;items\&#58; start\&#59;   gap\&#58; 28px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; min\&#45;width\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; flex\&#45;start\&#59;   gap\&#58; 12px\&#59;   margin\&#58; 0 0 28px\&#59;   padding\&#58; 12px 14px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;method \&#123;   flex\&#58; none\&#59;   padding\&#58; 2px 7px\&#59;   border\&#45;radius\&#58; 4px\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;blue\&#45;bg\&#44; \&#35;eaf3ff\&#41;\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 650\&#59;   line\&#45;height\&#58; 20px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#62; code \&#123;   padding\&#58; 2px 0\&#59;   border\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 13px\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59;   white\&#45;space\&#58; normal\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;group \&#43; \&#46;rkb\&#45;api\&#45;group \&#123; margin\&#45;top\&#58; 32px\&#59; \&#125; \&#47;\&#42; Keep the host\&#39;s heading levels\&#46; Only trim the start of each column\&#47;group\&#59;    empty anchor spans are not content\&#44; and later headings retain their spacing\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41;\&#58;not\&#40;\&#58;is\&#40;h2\&#44; h3\&#41;\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#123;   margin\&#58; 0\&#59;   padding\&#58; 18px 0\&#59;   border\&#45;bottom\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; border\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41; \&#123;   padding\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; baseline\&#59;   flex\&#45;wrap\&#58; wrap\&#59;   gap\&#58; 6px 8px\&#59;   margin\&#58; 0 0 9px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code \&#123;   padding\&#58; 0\&#59;   border\&#58; 0\&#59;   border\&#45;radius\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   white\&#45;space\&#58; normal\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#47;\&#42; Portal inline\&#45;code spacing is unsuitable for standalone field names\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;before\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;after \&#123;   content\&#58; none\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   padding\&#58; 1px 6px\&#59;   border\&#45;radius\&#58; 4px\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 400\&#59;   line\&#45;height\&#58; 1\&#46;65\&#59;   font\&#45;family\&#58; ui\&#45;monospace\&#44; SFMono\&#45;Regular\&#44; Menlo\&#44; Consolas\&#44; monospace\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; p\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ul\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ol \&#123;   margin\&#58; 8px 0\&#59;   color\&#58; inherit\&#59; \&#125; \&#47;\&#42; Include nested descriptions and lists\&#59; leave headings\&#44; badges and code alone\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#58;is\&#40;p\&#44; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; ul\&#44; ol\&#44; li\&#41; \&#123;   font\&#45;size\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#41;\&#59;   line\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93; \&#123; display\&#58; block\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#46;rkb\&#45;api\&#45;meta \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   font\&#45;size\&#58; 13px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#123;   margin\&#58; 16px 0 0 4px\&#59;   padding\&#45;left\&#58; 18px\&#59;   border\&#45;left\&#58; 2px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field \&#123; padding\&#45;block\&#58; 12px\&#59; \&#125; \&#47;\&#42; End each nesting rail at its last field\&#39;s content\&#44; without stacking tail gaps\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; padding\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#62; \&#46;rkb\&#45;api\&#45;description\&#58;last\&#45;child \&#62; \&#58;last\&#45;child \&#123;   margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;example\&#45;title \&#123;   margin\&#58; 0 0 10px\&#59;   padding\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;   align\&#45;self\&#58; start\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#58;is\&#40;\&#46;code\&#45;group\&#44; \&#46;code\&#45;block\&#44; \&#46;tabbed\&#45;codeblock\&#45;box\&#44; \&#46;help\&#45;code\&#45;block\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59;   min\&#45;width\&#58; 0\&#59; \&#125; \&#47;\&#42; A readable fallback before the portal wraps a compiled code block\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre \&#123;   margin\&#58; 0\&#59;   padding\&#58; 16px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   overflow\&#58; auto\&#59;   font\&#45;size\&#58; 13px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#47;\&#42; Budget room for two code panes plus tabs\&#44; headers and spacing\&#46; Scroll only    code content\&#59; native expandable roots retain their own height and overflow\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#46;code\&#45;block\&#45;background\&#91;data\&#45;component\&#45;part\&#61;\&#34;code\&#45;block\&#45;root\&#34;\&#93;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;hidden\&#41;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;auto\&#41; \&#123;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41;\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#58;where\&#40;\&#46;icms\&#45;help\&#45;docs\&#45;content\&#41; \&#46;rkb\&#45;api\&#45;examples pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#47;\&#42; Opt\&#45;in code scrolling on Help Center only\&#46; Keep native expandable heights\&#46; \&#42;\&#47; \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;code\&#45;height\&#44; 400px\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125;  \&#47;\&#42; The portal\&#39;s overflow\&#58;hidden otherwise becomes sticky\&#39;s scrolling ancestor\&#46; \&#42;\&#47; \&#46;markdown\&#45;body\&#58;has\&#40;\&#46;rkb\&#45;api\&#41; \&#123; overflow\&#58; clip\&#59; \&#125; \&#46;markdown\&#45;body \&#46;rkb\&#45;api \&#123; \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; 128px\&#59; \&#125;  \&#47;\&#42; Use available article width\&#44; not the outer browser width\&#46; \&#42;\&#47; \&#64;container rkb\&#45;api \&#40;min\&#45;width\&#58; 720px\&#41; \&#123;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1\&#46;12fr\&#41; minmax\&#40;0\&#44; 1fr\&#41;\&#59; gap\&#58; 36px\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;     position\&#58; sticky\&#59;     top\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41;\&#59;   \&#125; \&#125; \&#47;\&#42; Keep wide example groups sticky even when content extends below the viewport\&#46; \&#42;\&#47; \&#64;media print \&#123;   \&#46;rkb\&#45;api \&#123; container\&#45;type\&#58; normal\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; display\&#58; block\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; position\&#58; static\&#59; max\&#45;height\&#58; none\&#59; overflow\&#58; visible\&#59; \&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#58; none \&#33;important\&#59; \&#125;   \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123; max\&#45;height\&#58; none \&#33;important\&#59; overflow\&#58; visible\&#59; \&#125; \&#125;\</style> \{/\* rkb-api-style:end \*/}  /\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)):not(:is(h2, h3)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

## 前提 <span id="h-sc-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。创建会话前需先有智能体和运行环境，分别详见[Agent](/zh/model-studio/agent-api)与[Environment](/zh/model-studio/environment-api)。挂载百炼记忆库时，需已开通百炼记忆服务。

## 接口 <span id="h-sc-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-sc-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          绑定的智能体引用对象，只传 `id` 即引用；可锁定版本，并按需建立会话级覆盖，见[会话级配置覆盖](#h-sc-override)

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID，格式 `agent_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

              要锁定的版本号；不传使用最新版本
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          绑定的运行环境 ID。环境配置预装包时创建后可能需要预热，准备中的环境不可被会话绑定（返回 invalid\_parameter），需等待预热完成
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandbox</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          沙箱快照持久化配置。省略时保持原有会话创建行为

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_snapshot</code><span className="rkb-api-type">boolean</span><span className="rkb-api-required">必填</span></div>

              是否为当前 Session 开启沙箱快照持久化。传入 `sandbox` 时必填；挂载 Git 仓库时必须为 `true`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>snapshot\_persistent\_seconds</code><span className="rkb-api-type">integer</span><span className="rkb-api-required">条件必填</span></div>

              单份快照的保留时间，单位秒，取值 86400～2592000（1～30 天）。`enable_snapshot=true` 时必填；API 不会自动补齐
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>title</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          会话标题，便于在列表中辨识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          创建时挂载的资源列表。

          <Accordion title="文件项">
            - `type`：固定为 `file`
            - `file_id`：已上传的文件 ID
            - `mount_path`：挂载路径，必须以 `/uploads/` 开头，实际路径会加上 `/mnt/session` 前缀
          </Accordion>

          <Accordion title="记忆项">
            - `type`：固定为 `memory_store`
            - `provider`：`default` / `agentstudio_memory`，省略时为 `default`
            - `memory_store_id`：必填
            - `entity_id`：百炼记忆必填
            - `access`：`read_only` / `read_write`，默认 `read_write`
            - `description`：百炼记忆的挂载用途描述
            - `project_ids`：百炼事实和技能记忆规则 ID，每条挂载合计最多 5 个
            - `profile_schema`：百炼画像模板 ID，最多一个
            - `instructions`：内置记忆的挂载说明，最长 4096 字符
          </Accordion>

          内置记忆的挂载路径由服务端生成；百炼记忆无挂载路径。详见[记忆库](/zh/model-studio/managed-agents-memory-store)

          <Accordion title="Git 仓库项">
            - `type`：固定为 `git_repository`
            - `url`：HTTPS 克隆地址。使用 `authorization_token` 时，地址必须包含用户名，例如 `https://username@gitlab.com/group/project.git`；不能包含密码或 Token
            - `authorization_token`：访问令牌或密码，公开仓库可省略；查询接口不返回该字段
            - `mount_path`：挂载路径，必须以 `/workspace/` 开头且 `/workspace/` 后不能为空；省略时由服务端按仓库名生成，实际路径以响应为准。同一会话内不能重复
            - `checkout`：检出模式，支持分支检出或提交检出；省略时使用仓库默认分支
              - 分支检出：`{"type":"branch","name":"main"}`
              - 提交检出：`{"type":"commit","sha":"<完整 SHA>"}`
          </Accordion>

          <Note>
            挂载 Git 仓库的会话必须同时设置 `sandbox.enable_snapshot=true` 和整数 `snapshot_persistent_seconds`（86400～2592000 秒），API 不会自动补齐。Git 仓库只能在创建会话时绑定，创建后不能新增、删除或改绑 URL、`mount_path`、`checkout`；单个会话最多 10 个 Git 仓库。凭据可通过[更新 Git 仓库凭据](/zh/model-studio/session-resource-update)轮换。
          </Note>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array of string</span><span className="rkb-api-optional">可选</span></div>

          Vault ID 列表。将指定 Vault 中的 Credential 注入会话运行环境，使智能体可访问对应密钥
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值，不影响模型行为
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_configs</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          会话级 MCP 请求头，独立于 `agent`，见[会话级 MCP 请求头](#h-sc-mcp)。省略时为空数组

          - `provider`：只接受 `default` 或 `agentstudio_memory`，显式传 `null`、空串或其他值会返回参数错误。
          - `entity_id`：仅用于百炼记忆，是挂载绑定的实体 ID，不是云账号 UID，也不是 Session 顶层字段。
          - `project_ids`：省略或为空数组时使用记忆库预置的"默认项目"事实记忆规则（默认有效期 180 天，不可删除、可编辑）；空数组不表示关闭抽取。
          - `profile_schema`：省略时不启用画像能力，不自动补入默认模板，且不计入 5 条规则。
          - 内置记忆：沿用 `memory_store_id`、`access` 和 `instructions` 字段。

          <Note>
            同一会话绑定多个 Vault 时，不同 Vault 之间的 `secret_name` 不能重复，也不要使用前缀相同的名称（例如 `API_KEY` 与 `API_KEY_V2`），否则创建会话返回 400 `invalid_parameter`（Invalid request）。
          </Note>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">string</span></div>

              `default` 或 `agentstudio_memory`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>entity\_id</code><span className="rkb-api-type">string</span></div>

              百炼记忆的挂载绑定实体 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>project\_ids</code><span className="rkb-api-type">array\<string></span></div>

              百炼事实和技能记忆规则 ID；省略或为空数组时使用预置的"默认项目"事实记忆规则（默认有效期 180 天，不可删除、可编辑）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>profile\_schema</code><span className="rkb-api-type">string</span></div>

              用户画像模板 ID；省略时不启用画像能力，不自动补入默认模板
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span></div>

              记忆库 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>access</code><span className="rkb-api-type">string</span></div>

              记忆库访问权限
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string</span></div>

              记忆使用说明
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sc-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "agent": {"type": "agent", "id": "agent_xxx"},
            "environment_id": "env_xxx",
            "title": "Q3 销售数据分析",
            "resources": [
              {"type": "file", "file_id": "file_xxx", "mount_path": "/uploads/workspace/data.csv"}
            ],
            "vault_ids": ["vlt_xxx"],
            "metadata": {"biz_ticket_id": "1234"},
            "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"}
          }'
        ```

        ```python Python
        session = client.sessions.create(
            agent={"type": "agent", "id": "agent_xxx"},
            environment_id="env_xxx",
            title="Q3 销售数据分析",
            resources=[
                {"type": "file", "file_id": "file_xxx", "mount_path": "/uploads/workspace/data.csv"},
            ],
            vault_ids=["vlt_xxx"],
            metadata={"biz_ticket_id": "1234"},
            environment_variables={"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"},
        )
        print(session.id, session.status)
        ```

        ```java Java
        Map<String, String> metadata = new HashMap<>();
        metadata.put("biz_ticket_id", "1234");

        Map<String, String> environmentVariables = new HashMap<>();
        environmentVariables.put("API_BASE_URL", "https://api.example.com");
        environmentVariables.put("LOG_LEVEL", "info");

        Session session = client.sessions().create(SessionCreateParam.builder()
            .agent(SessionAgent.ofOverride(Map.of("type", "agent", "id", "agent_xxx")))
            .environmentId("env_xxx")
            .title("Q3 销售数据分析")
            .resources(List.of(SessionResource.builder()
                .type("file")
                .fileId("file_xxx")
                .mountPath("/uploads/workspace/data.csv")
                .build()))
            .vaultIds(List.of("vlt_xxx"))
            .metadata(metadata)
            .environmentVariables(environmentVariables)
            .build());
        System.out.println(session.getId() + " " + session.getStatus());
        ```
      </CodeGroup>

      ### Git 仓库挂载示例 <span id="h-sc-git" />

      挂载 Git 仓库时，必须同时设置 `sandbox.enable_snapshot=true` 和整数 `snapshot_persistent_seconds`（86400～2592000 秒），API 不会自动补齐。公开仓库可省略 `authorization_token`；私有仓库在 `resources` 中单独传 `authorization_token`，不要写进仓库地址。

      ```json
      {
        "agent": {
          "type": "agent",
          "id": "agent_xxx"
        },
        "environment_id": "env_xxx",
        "sandbox": {
          "enable_snapshot": true,
          "snapshot_persistent_seconds": 259200
        },
        "resources": [
          {
            "type": "git_repository",
            "url": "https://gitlab.com/group/project.git",
            "mount_path": "/workspace/project",
            "checkout": {
              "type": "branch",
              "name": "main"
            }
          }
        ]
      }
      ```

      ### 百炼记忆挂载示例 <span id="h-sc-memory-bailian" />

      挂载百炼记忆库时，将 `provider` 设为 `agentstudio_memory`，并填写 `entity_id`：

      ```json
      {
        "agent": {
          "type": "agent",
          "id": "agent_xxx"
        },
        "environment_id": "env_xxx",
        "resources": [
          {
            "type": "memory_store",
            "provider": "agentstudio_memory",
            "memory_store_id": "0123456789abcdef0123456789abcdef",
            "entity_id": "customer_001",
            "access": "read_write",
            "description": "保存客户确认的业务约定、可复用经验和沟通偏好",
            "project_ids": ["fact_rule_demo", "skill_rule_demo"],
            "profile_schema": "profile_schema_demo"
          }
        ]
      }
      ```

      `memory_store_id` 是百炼记忆库 ID，不要求 `memstore_` 前缀。规则与画像模板的默认行为详见[记忆库](/zh/model-studio/managed-agents-memory-store#h-ms-bailian)。

      需要开启沙箱持久化时，在请求体中增加 `sandbox` 字段，例如：

      ```json
      {
        "sandbox": {
          "enable_snapshot": true,
          "snapshot_persistent_seconds": 172800
        }
      }
      ```

      省略该字段时默认不开启。保留期内的恢复规则与到期行为见[沙箱持久化](/zh/model-studio/managed-agents-session-operations#h-sandbox-persistence)。
    </div>
  </div>
</div>

## 会话级配置覆盖 <span id="h-sc-override" />

`agent` 对象可仅引用智能体，也可附带覆盖字段建立会话级覆盖：覆盖只修改本会话的配置快照，不改动智能体本身，多个会话可基于同一智能体各自定制。对象字段如下：

| 字段            | 必填 | 类型            | 说明                                                                                                      |
| ------------- | -- | ------------- | ------------------------------------------------------------------------------------------------------- |
| `type`        | 否  | string        | `agent`（仅引用）或 `agent_with_overrides`（引用并覆盖）。携带覆盖字段时必须显式传 `agent_with_overrides`，否则返回 invalid\_parameter |
| `id`          | 是  | string        | 智能体 ID                                                                                                  |
| `version`     | 否  | integer       | 锁定的智能体版本号，省略时使用当前最新版本；版本不存在时返回 not\_found                                                               |
| `system`      | 否  | string / null | 覆盖系统提示词。省略时继承智能体源配置；空字符串明确使用空提示词                                                                        |
| `tools`       | 否  | array / null  | 覆盖工具包配置，结构与[创建 Agent](/zh/model-studio/agent-create)的 `tools` 一致                                        |
| `mcp_servers` | 否  | array / null  | 覆盖挂载的 MCP Server 列表，结构与创建 Agent 的 `mcp_servers` 一致                                                      |
| `skills`      | 否  | array / null  | 覆盖挂载的技能列表，结构与创建 Agent 的 `skills` 一致                                                                     |

覆盖字段的取值语义（createSession 与[更新 Session](/zh/model-studio/session-update)一致）：

| 取值               | 效果          |
| ---------------- | ----------- |
| 省略               | 继承智能体源配置    |
| `null`           | 不建立覆盖，继承源配置 |
| `[]`（数组字段）       | 明确覆盖为空      |
| `""`（仅 `system`） | 明确使用空提示词    |

## 会话级 MCP 请求头 <span id="h-sc-mcp" />

`mcp_configs` 为指定 MCP Server 的全部请求注入自定义 Header，常用于透传租户 ID、鉴权 token。每项含 `mcp_server_name`（MCP Server 名称）与 `headers`（键值对，key 与 value 均为字符串）。传入不存在的 MCP Server 名称不报错，该配置不生效。按会话动态传值的接入方法与示例见[自定义 MCP 与 Skills](/zh/model-studio/managed-agents-custom-mcp-skills#h-cm-dynamic-header)。

创建会话的完整请求示例：

<CodeGroup>
  ```bash curl
  curl -X POST "$AGENTSTUDIO_URL/sessions" \
    -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
    -H "Content-Type: application/json" \
    -d '{
      "agent": {
        "type": "agent_with_overrides",
        "id": "agent_xxx",
        "system": "你是本会话专用的数据核对助手，只输出核对结论。"
      },
      "environment_id": "env_xxx",
      "mcp_configs": [
        {"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}
      ]
    }'
  ```

  ```python Python
  session = client.sessions.create(
      agent={"type": "agent_with_overrides", "id": "agent_xxx",
             "system": "你是本会话专用的数据核对助手，只输出核对结论。"},
      environment_id="env_xxx",
      mcp_configs=[{"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}],
  )
  ```

  ```java Java
  Map<String, Object> agentOverride = Map.of(
      "type", "agent_with_overrides",
      "id", "agent_xxx",
      "system", "你是本会话专用的数据核对助手，只输出核对结论。");
  Map<String, String> headers = Map.of("X-Tenant-Id", "tenant-demo");

  Session session = client.sessions().create(SessionCreateParam.builder()
      .agent(agentOverride)
      .environmentId("env_xxx")
      .mcpConfigs(List.of(Map.of(
          "mcp_server_name", "crm",
          "headers", headers)))
      .build());
  ```
</CodeGroup>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-sc-dto" />

        响应为 Session 对象。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          会话 ID，格式 `sesn_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          会话状态：`idle` / `running` / `terminated`。新建会话为 `idle`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          智能体配置完整快照，含 `id` / `version` / `name` / `model` / `system` / `tools` 等；会话级覆盖已并入快照

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID，格式 `agent_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

              要锁定的版本号；不传使用最新版本
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

          绑定的运行环境 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array</span></div>

          挂载的资源列表。

          <Accordion title="文件项">
            - `id`：资源 ID
            - `type`：资源类型
            - `file_id`：内部副本 ID
            - `mount_path`：含前缀的完整路径
          </Accordion>

          <Accordion title="记忆项">
            - `id`：服务端生成的挂载 ID，与 `memory_store_id` 不同，创建时不传
            - `type`：资源类型
            - `provider`：记忆提供方
            - `memory_store_id`：记忆库 ID
            - `name`：可选，可能为空
            - `access`：访问权限
          </Accordion>

          <Accordion title="百炼记忆项">
            - `entity_id`：百炼记忆实体 ID
            - `project_ids`：百炼事实和技能记忆规则 ID
            - `profile_schema`：百炼画像模板 ID
            - `description`：创建时保存的挂载描述，未填时可为空
            - 不返回 `mount_path`
          </Accordion>

          <Accordion title="内置记忆项">
            - `file_id`：固定为 `null`
            - `description`：记忆库元数据
            - `instructions`：挂载说明
            - `mount_path`：服务端生成，如 `/mnt/memory/<名称>`
          </Accordion>

          <Accordion title="Git 仓库项">
            - `id`：资源 ID，格式 `sesrsc_<ULID>`
            - `type`：固定为 `git_repository`
            - `url`：仓库的 HTTPS 地址；不含凭据
            - `mount_path`：仓库在会话沙箱中的实际挂载路径，例如 `/workspace/project`
            - `checkout`：创建时指定的检出目标，包含 `type` 与 `name`（分支）或 `sha`（提交）；省略时为 `null`
            - 不返回 `authorization_token`
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>title</code><span className="rkb-api-type">string</span></div>

          会话标题
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandbox</code><span className="rkb-api-type">object</span></div>

          沙箱快照持久化配置；未配置时省略

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_snapshot</code><span className="rkb-api-type">boolean</span></div>

              当前 Session 是否开启快照持久化
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>snapshot\_persistent\_seconds</code><span className="rkb-api-type">integer</span></div>

              单份快照配置的保留时间，单位秒；未配置时不返回
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string / null</span></div>

          归档时间，未归档时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span></div>

          会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取
        </div>

        百炼记忆挂载只返回创建时选择的规则和画像模板 ID，不补入默认规则或模板；不返回记忆正文、画像值或完整规则定义。

        本响应不含 `mcp_configs`；通过[获取 Session](/zh/model-studio/session-get)查询。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-sc-resp" />

      会话详情嵌入完整的智能体快照。

      ```json
      {
        "id": "sesn_xxx",
        "type": "session",
        "status": "idle",
        "agent": {
          "id": "agent_xxx",
          "type": "agent",
          "version": 1,
          "name": "data-analyst",
          "description": null,
          "model": {"id": "qwen3.7-max"},
          "system": "你是数据分析专家，使用 pandas 处理 CSV 文件。",
          "tools": []
        },
        "environment_id": "env_xxx",
        "title": "Q3 销售数据分析",
        "resources": [
          {
            "id": "sesrsc_xxx",
            "type": "file",
            "file_id": "file_xxx",
            "mount_path": "/mnt/session/uploads/workspace/data.csv",
            "created_at": "2026-05-28T08:23:11Z",
            "updated_at": "2026-05-28T08:23:11Z"
          }
        ],
        "metadata": {"biz_ticket_id": "1234"},
        "archived_at": null,
        "created_at": "2026-05-28T08:23:11Z",
        "updated_at": "2026-05-28T08:23:11Z",
        "request_id": "xxx",
        "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"}
      }
      ```
    </div>
  </div>
</div>

### 沙箱配置响应示例

创建成功且开启沙箱持久化时，`sandbox` 只返回配置：

```json
{
  "sandbox": {
    "enable_snapshot": true,
    "snapshot_persistent_seconds": 172800
  }
}
```

当前快照状态和统计字段通过[获取 Session](/zh/model-studio/session-get)查询。

## 配置锁定 <span id="h-sc-lock" />

会话创建时拍摄智能体当时最新版本的完整快照（嵌入到会话详情的 `agent` 字段）。后续编辑智能体只影响新建会话，已有会话继续使用快照中的配置。会话级配置目前仅支持通过 API 设置，控制台创建的会话为只读快照。会话创建后可继续修改会话级配置，见[更新 Session](/zh/model-studio/session-update)。
