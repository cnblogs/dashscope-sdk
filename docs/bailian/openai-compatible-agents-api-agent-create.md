> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Agent

> 创建一个可复用的 Agent 配置，保存模型、指令、工具与多 Agent 设置。

<meta property="og:title" content="创建 Agent" />

<style>\{/\* rkb-api-style:start \*/} \<style>\&#47;\&#42; API sections\&#58; shared markup\&#44; theme\&#45;aware presentation\&#44; no document JavaScript\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;accent\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;primary\&#44; \&#35;1677ff\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;muted\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;text\&#45;secondary\&#44; \&#35;667085\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;border\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;border\&#44; \&#35;e4e7ec\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;surface\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;bg\&#45;secondary\&#44; \&#35;f7f8fa\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;b42318\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;fef3f2\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#58; 14px\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#58; 1\&#46;75\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; calc\&#40;var\&#40;\&#45;\&#45;topbar\&#45;height\&#44; 112px\&#41; \&#43; 16px\&#41;\&#59;   container\&#45;type\&#58; inline\&#45;size\&#59;   container\&#45;name\&#58; rkb\&#45;api\&#59;   margin\&#45;block\&#58; 24px 36px\&#59;   min\&#45;width\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;family\&#58; inherit\&#59; \&#125;  \&#46;rkb\&#45;api\&#44; \&#46;rkb\&#45;api \&#42; \&#123; box\&#45;sizing\&#58; border\&#45;box\&#59; \&#125; \&#46;dark \&#46;rkb\&#45;api\&#44; \&#91;data\&#45;theme\&#61;\&#34;dark\&#34;\&#93; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;fda29b\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;3b1d20\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123;   display\&#58; grid\&#59;   grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1fr\&#41;\&#59;   align\&#45;items\&#58; start\&#59;   gap\&#58; 28px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; min\&#45;width\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; flex\&#45;start\&#59;   gap\&#58; 12px\&#59;   margin\&#58; 0 0 28px\&#59;   padding\&#58; 12px 14px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;method \&#123;   flex\&#58; none\&#59;   padding\&#58; 2px 7px\&#59;   border\&#45;radius\&#58; 4px\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;blue\&#45;bg\&#44; \&#35;eaf3ff\&#41;\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 650\&#59;   line\&#45;height\&#58; 20px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#62; code \&#123;   padding\&#58; 2px 0\&#59;   border\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 13px\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59;   white\&#45;space\&#58; normal\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;group \&#43; \&#46;rkb\&#45;api\&#45;group \&#123; margin\&#45;top\&#58; 32px\&#59; \&#125; \&#47;\&#42; Keep the host\&#39;s heading levels\&#46; Only trim the start of each column\&#47;group\&#59;    empty anchor spans are not content\&#44; and later headings retain their spacing\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41;\&#58;not\&#40;\&#58;is\&#40;h2\&#44; h3\&#41;\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#123;   margin\&#58; 0\&#59;   padding\&#58; 18px 0\&#59;   border\&#45;bottom\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; border\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41; \&#123;   padding\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; baseline\&#59;   flex\&#45;wrap\&#58; wrap\&#59;   gap\&#58; 6px 8px\&#59;   margin\&#58; 0 0 9px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code \&#123;   padding\&#58; 0\&#59;   border\&#58; 0\&#59;   border\&#45;radius\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   white\&#45;space\&#58; normal\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#47;\&#42; Portal inline\&#45;code spacing is unsuitable for standalone field names\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;before\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;after \&#123;   content\&#58; none\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   padding\&#58; 1px 6px\&#59;   border\&#45;radius\&#58; 4px\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 400\&#59;   line\&#45;height\&#58; 1\&#46;65\&#59;   font\&#45;family\&#58; ui\&#45;monospace\&#44; SFMono\&#45;Regular\&#44; Menlo\&#44; Consolas\&#44; monospace\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; p\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ul\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ol \&#123;   margin\&#58; 8px 0\&#59;   color\&#58; inherit\&#59; \&#125; \&#47;\&#42; Include nested descriptions and lists\&#59; leave headings\&#44; badges and code alone\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#58;is\&#40;p\&#44; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; ul\&#44; ol\&#44; li\&#41; \&#123;   font\&#45;size\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#41;\&#59;   line\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93; \&#123; display\&#58; block\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#46;rkb\&#45;api\&#45;meta \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   font\&#45;size\&#58; 13px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#123;   margin\&#58; 16px 0 0 4px\&#59;   padding\&#45;left\&#58; 18px\&#59;   border\&#45;left\&#58; 2px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field \&#123; padding\&#45;block\&#58; 12px\&#59; \&#125; \&#47;\&#42; End each nesting rail at its last field\&#39;s content\&#44; without stacking tail gaps\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; padding\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#62; \&#46;rkb\&#45;api\&#45;description\&#58;last\&#45;child \&#62; \&#58;last\&#45;child \&#123;   margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;example\&#45;title \&#123;   margin\&#58; 0 0 10px\&#59;   padding\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;   align\&#45;self\&#58; start\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#58;is\&#40;\&#46;code\&#45;group\&#44; \&#46;code\&#45;block\&#44; \&#46;tabbed\&#45;codeblock\&#45;box\&#44; \&#46;help\&#45;code\&#45;block\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59;   min\&#45;width\&#58; 0\&#59; \&#125; \&#47;\&#42; A readable fallback before the portal wraps a compiled code block\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre \&#123;   margin\&#58; 0\&#59;   padding\&#58; 16px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   overflow\&#58; auto\&#59;   font\&#45;size\&#58; 13px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#47;\&#42; Budget room for two code panes plus tabs\&#44; headers and spacing\&#46; Scroll only    code content\&#59; native expandable roots retain their own height and overflow\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#46;code\&#45;block\&#45;background\&#91;data\&#45;component\&#45;part\&#61;\&#34;code\&#45;block\&#45;root\&#34;\&#93;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;hidden\&#41;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;auto\&#41; \&#123;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41;\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#58;where\&#40;\&#46;icms\&#45;help\&#45;docs\&#45;content\&#41; \&#46;rkb\&#45;api\&#45;examples pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#47;\&#42; Opt\&#45;in code scrolling on Help Center only\&#46; Keep native expandable heights\&#46; \&#42;\&#47; \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;code\&#45;height\&#44; 400px\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125;  \&#47;\&#42; The portal\&#39;s overflow\&#58;hidden otherwise becomes sticky\&#39;s scrolling ancestor\&#46; \&#42;\&#47; \&#46;markdown\&#45;body\&#58;has\&#40;\&#46;rkb\&#45;api\&#41; \&#123; overflow\&#58; clip\&#59; \&#125; \&#46;markdown\&#45;body \&#46;rkb\&#45;api \&#123; \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; 128px\&#59; \&#125;  \&#47;\&#42; Use available article width\&#44; not the outer browser width\&#46; \&#42;\&#47; \&#64;container rkb\&#45;api \&#40;min\&#45;width\&#58; 720px\&#41; \&#123;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1\&#46;12fr\&#41; minmax\&#40;0\&#44; 1fr\&#41;\&#59; gap\&#58; 36px\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;     position\&#58; sticky\&#59;     top\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41;\&#59;   \&#125; \&#125; \&#47;\&#42; Keep wide example groups sticky even when content extends below the viewport\&#46; \&#42;\&#47; \&#64;media print \&#123;   \&#46;rkb\&#45;api \&#123; container\&#45;type\&#58; normal\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; display\&#58; block\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; position\&#58; static\&#59; max\&#45;height\&#58; none\&#59; overflow\&#58; visible\&#59; \&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#58; none \&#33;important\&#59; \&#125;   \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123; max\&#45;height\&#58; none \&#33;important\&#59; overflow\&#58; visible\&#59; \&#125; \&#125;\</style> \{/\* rkb-api-style:end \*/}  /\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)):not(:is(h2, h3)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

## 接口 <span id="h-oa-agent-create-endpoint" />

成功返回 `201` 和完整 Agent 对象。创建只保存配置，不启动 Session、模型或 MCP 服务；相同请求体重复提交会创建新资源。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-agent-create-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模型 ID，必须命中当前工作空间可用的模型，否则返回 `404 model_not_found`。可选模型见[可选模型](#h-oa-agent-create-models)。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          展示名称，最多 128 字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          追加到 Agent 默认指令的自定义指令，最多 1,048,576 字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          元数据，字符串键值对；建议最多 16 项，key 建议最多 64 字符，value 建议最多 512 字符。全部值必须是字符串。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          推理配置，包含以下字段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              推理强度：`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              推理摘要：`concise`、`detailed`、`auto`。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          文本输出配置，包含以下字段。

          <div className="rkb-api-children">
            <Accordion title="format">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  输出格式类型，固定为 `text`。
                </div>
              </div>
            </Accordion>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>verbosity</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              输出详细程度，`low`、`medium`、`high`；Session 执行侧当前只接受 `medium`。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array / null</span><span className="rkb-api-optional">可选</span></div>

          工具配置。每个工具必须提供 `type`，当前支持 `function`、`mcp`、`web_search`。创建只保存配置，不代表工具可执行。

          <Accordion title="属性">
            <Accordion title="function">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  函数名称
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string / null</span><span className="rkb-api-required">必填</span></div>

                  函数说明，可以传 `null`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                  函数入参 JSON Schema，必须声明 `type: object`
                </div>
              </div>
            </Accordion>

            <Accordion title="mcp">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>server\_label</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  MCP 服务标识
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>transport</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                  传输配置，见下方分支

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      传输类型，`http` 或 `stdio`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>server\_url</code><span className="rkb-api-type">string / null</span><span className="rkb-api-required">条件必填</span></div>

                      MCP 服务地址
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>headers</code><span className="rkb-api-type">object\<string,string> / null</span><span className="rkb-api-optional">可选</span></div>

                      附加 HTTP 请求头，不要放密钥
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>command</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                      启动命令
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>cwd</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                      工作目录，必须是绝对路径，路径段不能是 `.` 或 `..`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>args</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

                      命令参数
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_tools</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

                  允许调用的工具名列表；`null` 表示不过滤
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                  是否要求 MCP 初始化成功
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>connection\_origin</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                  连接来源，`service` 或 `environment`，默认 `service`
                </div>
              </div>
            </Accordion>

            <Accordion title="web_search">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  工具类型，固定为 `web_search`
                </div>
              </div>
            </Accordion>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>multi\_agent</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          子 Agent 配置，包含以下字段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-required">必填</span></div>

              是否启用子 Agent 工具；父对象存在时必填。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_concurrent\_subagents</code><span className="rkb-api-type">integer / null</span><span className="rkb-api-optional">可选</span></div>

              并发子 Agent 上限；执行侧当前支持 `1..32`，默认 6。
            </div>
          </div>

          未知顶层字段不会报错，可能被过滤并记录，不能以请求未报错判断字段已经生效。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-agent-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "model": "qwen3.8-max",
            "name": "support-agent",
            "instructions": "回答简洁，必要时给出操作步骤。",
            "metadata": {"team": "support"}
          }'
        ```

        ```python Python
        agent = client.beta.agents.create(
            model="qwen3.8-max",
            name="support-agent",
            instructions="回答简洁，必要时给出操作步骤。",
            metadata={"team": "support"},
        )
        print(agent.id)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-agent-create-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Agent ID，按不透明字符串使用。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Agent 对象类型，固定为 `agent`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间的 Unix 秒时间戳。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近修改时间的 Unix 秒时间戳，不是版本号。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          展示名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span></div>

          元数据，保存的字符串键值对。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

          保存的模型 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span></div>

          推理配置。两项均可为 `null`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span></div>

              推理强度：`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span></div>

              推理摘要：`concise`、`detailed`、`auto`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span></div>

          文本输出配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

              输出格式。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string / null</span></div>

                  输出格式类型，固定为 `text`
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>verbosity</code><span className="rkb-api-type">string / null</span></div>

              输出详细程度，`low`、`medium`、`high`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span></div>

          保存的自定义指令。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array / null</span></div>

          保存的工具配置；每个分支只返回本分支字段

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>function</code><span className="rkb-api-type">object</span></div>

              Function 工具配置，返回 `name`、`description`、`parameters`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mcp</code><span className="rkb-api-type">object</span></div>

              MCP 工具配置，返回 `server_label`、`transport`、`allowed_tools`、`required`、`connection_origin`；`transport` 为 `http` 或 `stdio`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>web\_search</code><span className="rkb-api-type">object</span></div>

              Web Search 工具配置，返回 `type` 和已保存的配置
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>multi\_agent</code><span className="rkb-api-type">object / null</span></div>

          子 Agent 配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span></div>

              是否启用子 Agent 工具
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_concurrent\_subagents</code><span className="rkb-api-type">integer / null</span></div>

              最大并发子 Agent 数；不补默认值
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-agent-create-resp" />

      ```json
      {
        "id": "agent_xxx",
        "object": "agent",
        "created_at": 1794117521,
        "updated_at": 1794117521,
        "name": "support-agent",
        "metadata": {"team": "support"},
        "model": "qwen3.8-max",
        "reasoning": null,
        "text": null,
        "instructions": "回答简洁，必要时给出操作步骤。",
        "tools": null,
        "multi_agent": null
      }
      ```
    </div>
  </div>
</div>

## 可选模型 <span id="h-oa-agent-create-models" />

`model` 支持以下模型：

| **品牌**   | **模型 ID**       | **模型能力**       |
| -------- | --------------- | -------------- |
| 千问       | qwen4-max       | 推理模型、视觉理解、文本生成 |
| 千问       | qwen3.8-max     | 推理模型、视觉理解、文本生成 |
| 千问       | qwen3.7-max     | 推理模型、文本生成      |
| 千问       | qwen3.7-plus    | 推理模型、视觉理解、文本生成 |
| 千问       | qwen3.6-plus    | 推理模型、视觉理解、文本生成 |
| DeepSeek | deepseek-v4-pro | 推理模型、文本生成      |
| 智谱 AI    | glm-5.3         | 推理模型、文本生成      |
| 智谱 AI    | glm-5.2         | 推理模型、文本生成      |
| 月之暗面     | kimi-k3         | 推理模型、视觉理解、文本生成 |

具备视觉理解能力的模型可处理创建会话时传入的图片，详见[创建会话](/zh/model-studio/openai-compatible-agents-api-session-create)。

<Note>
  模型列表持续更新，以控制台创建 Agent 时的下拉列表为准。
</Note>

## 错误码 <span id="h-oa-agent-create-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                          | 解决方案                                                 |
| -------- | --------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`   | 按请求体说明补齐 `model`、修正字段类型和枚举、满足工具跨字段约束，并发送合法 JSON      |
| `400`    | `invalid_request_error` / `string_above_max_length` | 将 `instructions` 缩短到 1,048,576 字符以内                  |
| `401`    | `authentication_error` / `invalid_api_key`          | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `invalid_request_error` / `model_not_found`         | 改为当前工作空间可用的模型 ID                                     |
| `500`    | `server_error` / `server_error`                     | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |

鉴权、工作空间路由和限流错误可能由网关直接返回，结构可能与业务错误不同。
