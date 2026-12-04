> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Session

> 返回会话元数据、嵌入的智能体快照与资源列表。事件历史与消息内容通过事件 API 获取。

<meta property="og:title" content="获取 Session" />

<style>\{/\* rkb-api-style:start \*/} \<style>\&#47;\&#42; API sections\&#58; shared markup\&#44; theme\&#45;aware presentation\&#44; no document JavaScript\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;accent\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;primary\&#44; \&#35;1677ff\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;muted\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;text\&#45;secondary\&#44; \&#35;667085\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;border\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;border\&#44; \&#35;e4e7ec\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;surface\&#58; var\&#40;\&#45;\&#45;adoc\&#45;color\&#45;bg\&#45;secondary\&#44; \&#35;f7f8fa\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;b42318\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;fef3f2\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#58; 14px\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#58; 1\&#46;75\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; calc\&#40;var\&#40;\&#45;\&#45;topbar\&#45;height\&#44; 112px\&#41; \&#43; 16px\&#41;\&#59;   container\&#45;type\&#58; inline\&#45;size\&#59;   container\&#45;name\&#58; rkb\&#45;api\&#59;   margin\&#45;block\&#58; 24px 36px\&#59;   min\&#45;width\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;family\&#58; inherit\&#59; \&#125;  \&#46;rkb\&#45;api\&#44; \&#46;rkb\&#45;api \&#42; \&#123; box\&#45;sizing\&#58; border\&#45;box\&#59; \&#125; \&#46;dark \&#46;rkb\&#45;api\&#44; \&#91;data\&#45;theme\&#61;\&#34;dark\&#34;\&#93; \&#46;rkb\&#45;api \&#123;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#44; \&#35;fda29b\&#41;\&#59;   \&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;red\&#45;bg\&#44; \&#35;3b1d20\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123;   display\&#58; grid\&#59;   grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1fr\&#41;\&#59;   align\&#45;items\&#58; start\&#59;   gap\&#58; 28px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; min\&#45;width\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; flex\&#45;start\&#59;   gap\&#58; 12px\&#59;   margin\&#58; 0 0 28px\&#59;   padding\&#58; 12px 14px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;method \&#123;   flex\&#58; none\&#59;   padding\&#58; 2px 7px\&#59;   border\&#45;radius\&#58; 4px\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;adoc\&#45;badge\&#45;color\&#45;blue\&#45;bg\&#44; \&#35;eaf3ff\&#41;\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 650\&#59;   line\&#45;height\&#58; 20px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;endpoint \&#62; code \&#123;   padding\&#58; 2px 0\&#59;   border\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 13px\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59;   white\&#45;space\&#58; normal\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;group \&#43; \&#46;rkb\&#45;api\&#45;group \&#123; margin\&#45;top\&#58; 32px\&#59; \&#125; \&#47;\&#42; Keep the host\&#39;s heading levels\&#46; Only trim the start of each column\&#47;group\&#59;    empty anchor spans are not content\&#44; and later headings retain their spacing\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41;\&#58;not\&#40;\&#58;is\&#40;h2\&#44; h3\&#41;\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#123;   margin\&#58; 0\&#59;   padding\&#58; 18px 0\&#59;   border\&#45;bottom\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; border\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#58;is\&#40;\&#46;rkb\&#45;api\&#45;fields\&#44; \&#46;rkb\&#45;api\&#45;examples\&#44; \&#46;rkb\&#45;api\&#45;group\&#41; \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;nth\&#45;child\&#40;1 of \&#58;not\&#40;span\&#91;id\&#93;\&#58;empty\&#41;\&#41; \&#123;   padding\&#45;top\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#123;   display\&#58; flex\&#59;   align\&#45;items\&#58; baseline\&#59;   flex\&#45;wrap\&#58; wrap\&#59;   gap\&#58; 6px 8px\&#59;   margin\&#58; 0 0 9px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code \&#123;   padding\&#58; 0\&#59;   border\&#58; 0\&#59;   border\&#45;radius\&#58; 0\&#59;   background\&#58; transparent\&#59;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;accent\&#41;\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   white\&#45;space\&#58; normal\&#59;   overflow\&#45;wrap\&#58; anywhere\&#59; \&#125; \&#47;\&#42; Portal inline\&#45;code spacing is unsuitable for standalone field names\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;before\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#46;rkb\&#45;api\&#45;field\&#45;head \&#62; code\&#58;\&#58;after \&#123;   content\&#58; none\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   padding\&#58; 1px 6px\&#59;   border\&#45;radius\&#58; 4px\&#59;   font\&#45;size\&#58; 12px\&#59;   font\&#45;weight\&#58; 400\&#59;   line\&#45;height\&#58; 1\&#46;65\&#59;   font\&#45;family\&#58; ui\&#45;monospace\&#44; SFMono\&#45;Regular\&#44; Menlo\&#44; Consolas\&#44; monospace\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;type\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;optional \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;required \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#41;\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;required\&#45;bg\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; p\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ul\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; ol \&#123;   margin\&#58; 8px 0\&#59;   color\&#58; inherit\&#59; \&#125; \&#47;\&#42; Include nested descriptions and lists\&#59; leave headings\&#44; badges and code alone\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#58;is\&#40;p\&#44; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93;\&#44; ul\&#44; ol\&#44; li\&#41; \&#123;   font\&#45;size\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;size\&#41;\&#59;   line\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;body\&#45;line\&#45;height\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#91;data\&#45;as\&#61;\&#34;p\&#34;\&#93; \&#123; display\&#58; block\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;field \&#62; \&#46;rkb\&#45;api\&#45;meta \&#123;   color\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;muted\&#41;\&#59;   font\&#45;size\&#58; 13px\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#123;   margin\&#58; 16px 0 0 4px\&#59;   padding\&#45;left\&#58; 18px\&#59;   border\&#45;left\&#58; 2px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field \&#123; padding\&#45;block\&#58; 12px\&#59; \&#125; \&#47;\&#42; End each nesting rail at its last field\&#39;s content\&#44; without stacking tail gaps\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#123; padding\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;children \&#62; \&#46;rkb\&#45;api\&#45;field\&#58;last\&#45;child \&#62; \&#46;rkb\&#45;api\&#45;description\&#58;last\&#45;child \&#62; \&#58;last\&#45;child \&#123;   margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;example\&#45;title \&#123;   margin\&#58; 0 0 10px\&#59;   padding\&#58; 0\&#59;   color\&#58; inherit\&#59;   font\&#45;size\&#58; 14px\&#59;   font\&#45;weight\&#58; 600\&#59;   line\&#45;height\&#58; 1\&#46;6\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;   align\&#45;self\&#58; start\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; \&#58;last\&#45;child \&#123; margin\&#45;bottom\&#58; 0\&#59; \&#125; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#58;is\&#40;\&#46;code\&#45;group\&#44; \&#46;code\&#45;block\&#44; \&#46;tabbed\&#45;codeblock\&#45;box\&#44; \&#46;help\&#45;code\&#45;block\&#41; \&#123;   margin\&#45;top\&#58; 0\&#59;   min\&#45;width\&#58; 0\&#59; \&#125; \&#47;\&#42; A readable fallback before the portal wraps a compiled code block\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre \&#123;   margin\&#58; 0\&#59;   padding\&#58; 16px\&#59;   border\&#58; 1px solid var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;border\&#41;\&#59;   border\&#45;radius\&#58; 8px\&#59;   background\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;surface\&#41;\&#59;   overflow\&#58; auto\&#59;   font\&#45;size\&#58; 13px\&#59;   line\&#45;height\&#58; 1\&#46;7\&#59; \&#125; \&#47;\&#42; Budget room for two code panes plus tabs\&#44; headers and spacing\&#46; Scroll only    code content\&#59; native expandable roots retain their own height and overflow\&#46; \&#42;\&#47; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#62; pre\&#44; \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#46;code\&#45;block\&#45;background\&#91;data\&#45;component\&#45;part\&#61;\&#34;code\&#45;block\&#45;root\&#34;\&#93;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;hidden\&#41;\&#58;not\&#40;\&#46;overflow\&#45;y\&#45;auto\&#41; \&#123;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41;\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#58;where\&#40;\&#46;icms\&#45;help\&#45;docs\&#45;content\&#41; \&#46;rkb\&#45;api\&#45;examples pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#44; clamp\&#40;120px\&#44; calc\&#40;\&#40;100dvh \&#45; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41; \&#45; 240px\&#41; \&#47; 2\&#41;\&#44; 320px\&#41;\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125; \&#47;\&#42; Opt\&#45;in code scrolling on Help Center only\&#46; Keep native expandable heights\&#46; \&#42;\&#47; \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123;   height\&#58; auto \&#33;important\&#59;   max\&#45;height\&#58; var\&#40;\&#45;\&#45;rkb\&#45;code\&#45;height\&#44; 400px\&#41; \&#33;important\&#59;   overflow\&#45;y\&#58; auto\&#59; \&#125;  \&#47;\&#42; The portal\&#39;s overflow\&#58;hidden otherwise becomes sticky\&#39;s scrolling ancestor\&#46; \&#42;\&#47; \&#46;markdown\&#45;body\&#58;has\&#40;\&#46;rkb\&#45;api\&#41; \&#123; overflow\&#58; clip\&#59; \&#125; \&#46;markdown\&#45;body \&#46;rkb\&#45;api \&#123; \&#45;\&#45;rkb\&#45;api\&#45;top\&#58; 128px\&#59; \&#125;  \&#47;\&#42; Use available article width\&#44; not the outer browser width\&#46; \&#42;\&#47; \&#64;container rkb\&#45;api \&#40;min\&#45;width\&#58; 720px\&#41; \&#123;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; grid\&#45;template\&#45;columns\&#58; minmax\&#40;0\&#44; 1\&#46;12fr\&#41; minmax\&#40;0\&#44; 1fr\&#41;\&#59; gap\&#58; 36px\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123;     position\&#58; sticky\&#59;     top\&#58; var\&#40;\&#45;\&#45;rkb\&#45;api\&#45;top\&#41;\&#59;   \&#125; \&#125; \&#47;\&#42; Keep wide example groups sticky even when content extends below the viewport\&#46; \&#42;\&#47; \&#64;media print \&#123;   \&#46;rkb\&#45;api \&#123; container\&#45;type\&#58; normal\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;layout \&#123; display\&#58; block\&#59; \&#125;   \&#46;rkb\&#45;api \&#46;rkb\&#45;api\&#45;examples \&#123; position\&#58; static\&#59; max\&#45;height\&#58; none\&#59; overflow\&#58; visible\&#59; \&#45;\&#45;rkb\&#45;api\&#45;code\&#45;max\&#45;height\&#58; none \&#33;important\&#59; \&#125;   \&#46;icms\&#45;help\&#45;docs\&#45;content \&#46;rkb\&#45;code\&#45;height pre \&#123; max\&#45;height\&#58; none \&#33;important\&#59; overflow\&#58; visible\&#59; \&#125; \&#125;\</style> \{/\* rkb-api-style:end \*/}  /\* API sections: shared markup, theme-aware presentation, no document JavaScript. \*/ .rkb-api \{   --rkb-api-accent: var(--adoc-color-primary, #1677ff);   --rkb-api-muted: var(--adoc-color-text-secondary, #667085);   --rkb-api-border: var(--adoc-color-border, #e4e7ec);   --rkb-api-surface: var(--adoc-color-bg-secondary, #f7f8fa);   --rkb-api-required: var(--adoc-badge-color-red, #b42318);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #fef3f2);   --rkb-api-body-size: 14px;   --rkb-api-body-line-height: 1.75;   --rkb-api-top: calc(var(--topbar-height, 112px) + 16px);   container-type: inline-size;   container-name: rkb-api;   margin-block: 24px 36px;   min-width: 0;   color: inherit;   font-family: inherit; }  .rkb-api, .rkb-api \* \{ box-sizing: border-box; } .dark .rkb-api, \[data-theme="dark"] .rkb-api \{   --rkb-api-required: var(--adoc-badge-color-red, #fda29b);   --rkb-api-required-bg: var(--adoc-badge-color-red-bg, #3b1d20); } .rkb-api .rkb-api-layout \{   display: grid;   grid-template-columns: minmax(0, 1fr);   align-items: start;   gap: 28px; } .rkb-api .rkb-api-fields, .rkb-api .rkb-api-examples \{ min-width: 0; } .rkb-api .rkb-api-endpoint \{   display: flex;   align-items: flex-start;   gap: 12px;   margin: 0 0 28px;   padding: 12px 14px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   line-height: 1.6; } .rkb-api .rkb-api-method \{   flex: none;   padding: 2px 7px;   border-radius: 4px;   color: var(--rkb-api-accent);   background: var(--adoc-badge-color-blue-bg, #eaf3ff);   font-size: 12px;   font-weight: 650;   line-height: 20px; } .rkb-api .rkb-api-endpoint > code \{   padding: 2px 0;   border: 0;   background: transparent;   color: inherit;   font-size: 13px;   overflow-wrap: anywhere;   white-space: normal; } .rkb-api .rkb-api-group + .rkb-api-group \{ margin-top: 32px; } /\* Keep the host's heading levels. Only trim the start of each column/group;    empty anchor spans are not content, and later headings retain their spacing. \*/ .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > :nth-child(1 of :not(span\[id]:empty)):not(:is(h2, h3)) \{   margin-top: 0; } .rkb-api .rkb-api-field \{   margin: 0;   padding: 18px 0;   border-bottom: 1px solid var(--rkb-api-border);   overflow-wrap: anywhere; } .rkb-api .rkb-api-field:last-child \{ border-bottom: 0; } .rkb-api :is(.rkb-api-fields, .rkb-api-examples, .rkb-api-group) > .rkb-api-field:nth-child(1 of :not(span\[id]:empty)) \{   padding-top: 0; } .rkb-api .rkb-api-field-head \{   display: flex;   align-items: baseline;   flex-wrap: wrap;   gap: 6px 8px;   margin: 0 0 9px;   line-height: 1.7; } .rkb-api .rkb-api-field-head > code \{   padding: 0;   border: 0;   border-radius: 0;   background: transparent;   color: var(--rkb-api-accent);   font-size: 14px;   font-weight: 600;   white-space: normal;   overflow-wrap: anywhere; } /\* Portal inline-code spacing is unsuitable for standalone field names. \*/ .rkb-api .rkb-api-field .rkb-api-field-head > code::before, .rkb-api .rkb-api-field .rkb-api-field-head > code::after \{   content: none; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-required, .rkb-api .rkb-api-optional \{   padding: 1px 6px;   border-radius: 4px;   font-size: 12px;   font-weight: 400;   line-height: 1.65;   font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; } .rkb-api .rkb-api-type, .rkb-api .rkb-api-optional \{   color: var(--rkb-api-muted);   background: var(--rkb-api-surface); } .rkb-api .rkb-api-required \{   color: var(--rkb-api-required);   background: var(--rkb-api-required-bg); } .rkb-api .rkb-api-field > p, .rkb-api .rkb-api-field > \[data-as="p"], .rkb-api .rkb-api-field > ul, .rkb-api .rkb-api-field > ol \{   margin: 8px 0;   color: inherit; } /\* Include nested descriptions and lists; leave headings, badges and code alone. \*/ .rkb-api .rkb-api-field :is(p, \[data-as="p"], ul, ol, li) \{   font-size: var(--rkb-api-body-size);   line-height: var(--rkb-api-body-line-height); } .rkb-api .rkb-api-field > \[data-as="p"] \{ display: block; } .rkb-api .rkb-api-field > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-field > .rkb-api-meta \{   color: var(--rkb-api-muted);   font-size: 13px; } .rkb-api .rkb-api-children \{   margin: 16px 0 0 4px;   padding-left: 18px;   border-left: 2px solid var(--rkb-api-border); } .rkb-api .rkb-api-children > .rkb-api-field \{ padding-block: 12px; } /\* End each nesting rail at its last field's content, without stacking tail gaps. \*/ .rkb-api .rkb-api-children > .rkb-api-field:last-child \{ padding-bottom: 0; } .rkb-api .rkb-api-children > .rkb-api-field:last-child > .rkb-api-description:last-child > :last-child \{   margin-bottom: 0; } .rkb-api .rkb-api-example-title \{   margin: 0 0 10px;   padding: 0;   color: inherit;   font-size: 14px;   font-weight: 600;   line-height: 1.6; } .rkb-api .rkb-api-examples \{   align-self: start; } .rkb-api .rkb-api-examples > :last-child \{ margin-bottom: 0; } .rkb-api .rkb-api-examples :is(.code-group, .code-block, .tabbed-codeblock-box, .help-code-block) \{   margin-top: 0;   min-width: 0; } /\* A readable fallback before the portal wraps a compiled code block. \*/ .rkb-api .rkb-api-examples > pre \{   margin: 0;   padding: 16px;   border: 1px solid var(--rkb-api-border);   border-radius: 8px;   background: var(--rkb-api-surface);   overflow: auto;   font-size: 13px;   line-height: 1.7; } /\* Budget room for two code panes plus tabs, headers and spacing. Scroll only    code content; native expandable roots retain their own height and overflow. \*/ .rkb-api .rkb-api-examples > pre, .rkb-api .rkb-api-examples .code-block-background\[data-component-part="code-block-root"]:not(.overflow-y-hidden):not(.overflow-y-auto) \{   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px));   overflow-y: auto; } :where(.icms-help-docs-content) .rkb-api-examples pre \{   height: auto !important;   max-height: var(--rkb-api-code-max-height, clamp(120px, calc((100dvh - var(--rkb-api-top) - 240px) / 2), 320px)) !important;   overflow-y: auto; } /\* Opt-in code scrolling on Help Center only. Keep native expandable heights. \*/ .icms-help-docs-content .rkb-code-height pre \{   height: auto !important;   max-height: var(--rkb-code-height, 400px) !important;   overflow-y: auto; }  /\* The portal's overflow:hidden otherwise becomes sticky's scrolling ancestor. \*/ .markdown-body:has(.rkb-api) \{ overflow: clip; } .markdown-body .rkb-api \{ --rkb-api-top: 128px; }  /\* Use available article width, not the outer browser width. \*/ @container rkb-api (min-width: 720px) \{   .rkb-api .rkb-api-layout \{ grid-template-columns: minmax(0, 1.12fr) minmax(0, 1fr); gap: 36px; }   .rkb-api .rkb-api-examples \{     position: sticky;     top: var(--rkb-api-top);   } } /\* Keep wide example groups sticky even when content extends below the viewport. \*/ @media print \{   .rkb-api \{ container-type: normal; }   .rkb-api .rkb-api-layout \{ display: block; }   .rkb-api .rkb-api-examples \{ position: static; max-height: none; overflow: visible; --rkb-api-code-max-height: none !important; }   .icms-help-docs-content .rkb-code-height pre \{ max-height: none !important; overflow: visible; } }</style>

## 前提 <span id="h-sg-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-sg-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/{session_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sg-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-sg-dto" />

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

          会话状态：`idle` / `running` / `terminated`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>stop\_reason</code><span className="rkb-api-type">object / null</span></div>

          会话回到 `idle` 的原因，判别联合。`null`（`running`，或 `idle` 刚创建尚未产生结束原因）/ `{"type":"end_turn"}`（模型主动结束）/ `{"type":"retries_exhausted"}`（重试耗尽）/ `{"type":"requires_action","pending_batch_id":"...","pending_call_ids":[...]}`（等待工具审批，`pending_call_ids` 为待裁决调用列表）。仅在 `status=idle` 时用于判断交互状态；`running` 时为 `null`；`terminated` 是终态，客户端不应依赖其 `stop_reason`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `end_turn` / `requires_action` / `retries_exhausted`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>pending\_batch\_id</code><span className="rkb-api-type">string</span></div>

              待处理的工具审批批次 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>pending\_call\_ids</code><span className="rkb-api-type">array\<string></span></div>

              待裁决的工具调用 ID 列表
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          智能体配置完整快照，含 `id` / `version` / `name` / `model` / `system` / `tools` 等；会话级覆盖（若已设置）已并入快照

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
          <div className="rkb-api-field-head"><code>sandbox</code><span className="rkb-api-type">object</span></div>

          沙箱快照持久化配置与当前快照状态；未配置时省略

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_snapshot</code><span className="rkb-api-type">boolean</span></div>

              当前 Session 是否开启快照持久化
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>snapshot\_persistent\_seconds</code><span className="rkb-api-type">integer</span></div>

              单份快照配置的保留时间，单位秒；未配置时不返回
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>is\_persisting</code><span className="rkb-api-type">boolean</span></div>

              当前 Session 是否正在保留可用快照；尚未取得统计时可能不返回
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>predict\_release\_time</code><span className="rkb-api-type">string / null</span></div>

              当前快照预计释放时间，ISO 8601 UTC；没有当前快照时为 `null`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage.sandbox</code><span className="rkb-api-type">object</span></div>

          沙箱快照时长统计。创建响应中可能省略；已开启快照但尚未生成快照时，内部时长字段为 `null`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>session\_total\_persisted\_hours</code><span className="rkb-api-type">integer / null</span></div>

              历史快照累计保留小时数；尚无统计时为 `null`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>latest\_snapshot\_persisted\_hours</code><span className="rkb-api-type">integer / null</span></div>

              当前最新快照已保留小时数；没有当前快照时为 `null`
            </div>
          </div>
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
          <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array of object</span></div>

          挂载的资源列表。按 `type` 区分文件、记忆库和 Git 仓库；Git 仓库不返回 `authorization_token`。

          - `id`：资源 ID，格式 `sesrsc_<ULID>`
          - `type`：`file` / `memory_store` / `git_repository`
          - `file_id`：文件资源返回内部副本 ID；记忆库资源为 `null`
          - `memory_store_id` / `name` / `access` / `instructions`：记忆库资源的元数据与挂载配置
          - `url`：Git 仓库的 HTTPS 地址，不含凭据
          - `mount_path`：挂载路径。文件带 `/mnt/session/uploads` 前缀；Git 仓库为实际检出路径，例如 `/workspace/project`
          - `checkout`：Git 仓库创建时指定的检出目标，包含 `type` 与 `name`（分支）或 `sha`（提交）；省略时为 `null`
          - `created_at` / `updated_at`：资源创建与最近更新时间，ISO 8601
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
          <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span></div>

          会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array of string</span></div>

          绑定的 Vault ID 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_configs</code><span className="rkb-api-type">array of object</span></div>

          会话级 MCP 请求头，每项含 `mcp_server_name` 与 `headers`；未配置时为空数组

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

              百炼记忆项目 ID；省略或为空时使用默认规则
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>profile\_schema</code><span className="rkb-api-type">string</span></div>

              用户画像模板 ID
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
      ## 请求示例 <span id="h-sg-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions/sesn_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        session = client.sessions.retrieve("sesn_xxx")
        print(session.id, session.status, session.title)
        ```

        ```java Java
        Session session = client.sessions().retrieve("sesn_xxx");
        System.out.println(session.getId() + " " + session.getStatus() + " " + session.getTitle());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sg-resp" />

      ```json
      {
        "id": "sesn_xxx",
        "type": "session",
        "status": "idle",
        "stop_reason": {
          "type": "requires_action",
          "pending_batch_id": "response_xxx:9f2c...",
          "pending_call_ids": [
            "call_xxx"
          ]
        },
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
            "id": "sesrsc_zzz",
            "type": "git_repository",
            "url": "https://gitlab.com/group/project",
            "mount_path": "/workspace/project",
            "checkout": {"type": "branch", "name": "main"},
            "created_at": "2026-11-28T02:00:55Z",
            "updated_at": "2026-11-28T02:00:55Z"
          }
        ],
        "metadata": {"biz_ticket_id": "1234"},
        "archived_at": null,
        "created_at": "2026-05-28T08:23:11Z",
        "updated_at": "2026-05-28T08:23:25Z",
        "request_id": "xxx",
        "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"},
        "vault_ids": ["vlt_xxx"],
        "mcp_configs": [{"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}]
      }
      ```
    </div>
  </div>
</div>

### 沙箱快照响应示例

当前存在可用快照时：

```json
{
  "sandbox": {
    "enable_snapshot": true,
    "snapshot_persistent_seconds": 172800,
    "is_persisting": true,
    "predict_release_time": "2026-11-17T06:09:50Z"
  },
  "usage": {
    "sandbox": {
      "session_total_persisted_hours": 3,
      "latest_snapshot_persisted_hours": 1
    }
  }
}
```

已开启快照但尚未生成快照时：

```json
{
  "sandbox": {
    "enable_snapshot": true,
    "snapshot_persistent_seconds": 172800,
    "is_persisting": false,
    "predict_release_time": null
  },
  "usage": {
    "sandbox": {
      "session_total_persisted_hours": null,
      "latest_snapshot_persisted_hours": null
    }
  }
}
```
