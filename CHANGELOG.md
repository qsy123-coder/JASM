# Changelog

## [2.36.3](https://github.com/qsy123-coder/JASM/compare/v2.36.3...v2.36.3) (2026-12-04)


### Features

* **3dmigoto:** 支持写入全局变量 ([638696a](https://github.com/qsy123-coder/JASM/commit/638696a754e8fe2bf04b3cc71f560679241d101a))
* **core:** 新增读取 d3dx_user.ini 全局变量 ([7dc8fa9](https://github.com/qsy123-coder/JASM/commit/7dc8fa9103b4611b6672d94e030880eb9f72e185))
* **data-sync:** 游戏数据同步改走 COS 清单，流式下载并校验 SHA-256，串行化同步避免并发重载 ([d1cab13](https://github.com/qsy123-coder/JASM/commit/d1cab13781e9406230c1ae1f953c9e4e8cfd4b93))
* **fixer:** CLI 升级到 3.8.0 并新增 COS 配置源 ([bfd90fe](https://github.com/qsy123-coder/JASM/commit/bfd90fe47d420e955b010613b5a94d4498caa3ee))
* **fixer:** 修复时自动完成槽位第二阶段（保留新版） ([e3e4363](https://github.com/qsy123-coder/JASM/commit/e3e436325a5e6656cc5443dafdf28278f36f1e9d))
* **fixer:** 支持第二阶段 --resolve-session 调用 ([41943da](https://github.com/qsy123-coder/JASM/commit/41943da76026f82ec9edb7716e5da8bcc7e9aa0d))
* **fixer:** 构建期优先从 COS 同步修复配置 ([8ea2a1e](https://github.com/qsy123-coder/JASM/commit/8ea2a1e70196e2095d3c9cf1d779d48a3b7cc4d4))
* **fixer:** 槽位重叠修复固定按保留新版自动执行 ([6f664d1](https://github.com/qsy123-coder/JASM/commit/6f664d1a05c658185b34ba110715f13b6f126244))
* **fixer:** 解析第一阶段 finish 的槽位 session 与歧义项 ([2c3bfe3](https://github.com/qsy123-coder/JASM/commit/2c3bfe3c7abf5ba99155dcf303dace5557f39bda))
* **fixer:** 配置更新优先走 COS，Gitee/GitHub 回退 ([4637060](https://github.com/qsy123-coder/JASM/commit/4637060831b2e08413aed06d5d312168923e7c11))
* **ingame-menu:** manifest 记录原始标签 ([2c6ecbe](https://github.com/qsy123-coder/JASM/commit/2c6ecbed4f83824156939249d3ca3b7cf6ad4aa9))
* **ingame-menu:** 传递参考素材目录 ([f335eff](https://github.com/qsy123-coder/JASM/commit/f335effb101f4d2a5ff730dbd991ac1e5202fe92))
* **ingame-menu:** 传递行布局与主题 ([defd6a1](https://github.com/qsy123-coder/JASM/commit/defd6a13590076298042fdf64171ca77255cdb36))
* **ingame-menu:** 作者菜单检测跳过 DISABLED_ 文件 ([75eb3e9](https://github.com/qsy123-coder/JASM/commit/75eb3e9f054e25178a27550b9319e4e16d64e692))
* **ingame-menu:** 使用随包分发的字体 ([2869004](https://github.com/qsy123-coder/JASM/commit/2869004cabcbf64ff9703f116f3d225d57c3a78e))
* **ingame-menu:** 值显示序号总数并右对齐 ([e72a874](https://github.com/qsy123-coder/JASM/commit/e72a8742b98bbc8df0f9ab55d7a0eb077dd4af41))
* **ingame-menu:** 参考样式整体缩小 ([537c758](https://github.com/qsy123-coder/JASM/commit/537c758c0514fbfe82e1a88ca445a348f93fa717))
* **ingame-menu:** 参考素材主题按截图尺寸布局 ([0ad7e34](https://github.com/qsy123-coder/JASM/commit/0ad7e3462f67fc97e8bf7f636c5ee24e6ae78d0a))
* **ingame-menu:** 启用即生成、全量补齐与油光行注入 ([932b42a](https://github.com/qsy123-coder/JASM/commit/932b42acdbd1a7b4b600974f241db1f2b423e2cb))
* **ingame-menu:** 呼出键录制使用反向键名映射 ([3747929](https://github.com/qsy123-coder/JASM/commit/3747929ca15f830179e7b98e9dd3ba794fd2f039))
* **ingame-menu:** 增加三套自绘菜单主题 ([87036a3](https://github.com/qsy123-coder/JASM/commit/87036a35f38b6f467e76f805245f8e07490d2310))
* **ingame-menu:** 增加整块深色背板 ([4522c4a](https://github.com/qsy123-coder/JASM/commit/4522c4a61754628c1da8da2a68b7f0d8ca5e4e90))
* **ingame-menu:** 多形态行共用槽位，非当前形态不显示 ([5a9089f](https://github.com/qsy123-coder/JASM/commit/5a9089f833c49fffb03c73f38f9b19c278ee2959))
* **ingame-menu:** 字体路径选项并升到 v26 ([7b5d82f](https://github.com/qsy123-coder/JASM/commit/7b5d82f7e0df07ee3b85097c6abe5df6d963140d))
* **ingame-menu:** 安装后按开关自动生成菜单 ([2236759](https://github.com/qsy123-coder/JASM/commit/2236759c955c1f822c36159fe2a2f8185af5d63a))
* **ingame-menu:** 安装后自动生成菜单开关 ([b810eca](https://github.com/qsy123-coder/JASM/commit/b810eca97ab2e42fdda7b6acdffbc7a228fe568d))
* **ingame-menu:** 安装后自动生成菜单开关 ([4170e8b](https://github.com/qsy123-coder/JASM/commit/4170e8bd63affdce482eb3950161768820cb4203))
* **ingame-menu:** 安装向导启用后生成菜单 ([74fbab1](https://github.com/qsy123-coder/JASM/commit/74fbab10cd27a3915024a180e4e087f40339866d))
* **ingame-menu:** 左右修饰键与反向 ini 键名映射 ([9420d7d](https://github.com/qsy123-coder/JASM/commit/9420d7dc02fcca02b1ed2ddf93aefbf2505d3d1d))
* **ingame-menu:** 应用行顺序隐藏与主题 ([5c23464](https://github.com/qsy123-coder/JASM/commit/5c23464582d3c1a74c52f233c3a84becc262754c))
* **ingame-menu:** 开关保存与两处同步 ([4ab1a91](https://github.com/qsy123-coder/JASM/commit/4ab1a91fd5c19caa7b88f4bfb600e323911f85d4))
* **ingame-menu:** 录制呼出键并拒绝被占用的 F 键 ([f81e8b2](https://github.com/qsy123-coder/JASM/commit/f81e8b22de282811e3efe0145bc25a0c6e0ccc4a))
* **ingame-menu:** 按 ini 收集形态门控变量 ([9fd64cf](https://github.com/qsy123-coder/JASM/commit/9fd64cf3e1f03cc66e397c929c82e6b041e3361b))
* **ingame-menu:** 按全屏截图比例调整参考布局尺寸 ([4546864](https://github.com/qsy123-coder/JASM/commit/45468643e9b1d199c8dd3012e24fbb1d6529493c))
* **ingame-menu:** 按生成器版本判断菜单是否过期 ([35522d7](https://github.com/qsy123-coder/JASM/commit/35522d78a14300ff52b6445f1ee8c7c45369a414))
* **ingame-menu:** 提取角色模型 hash 用于逐角色门控 ([60e20ee](https://github.com/qsy123-coder/JASM/commit/60e20eeb6938b87e82b333d7464e911d19095cf2))
* **ingame-menu:** 支持内置字体并按 3 倍超采样渲染 ([b96d157](https://github.com/qsy123-coder/JASM/commit/b96d1571b8e865d142db04bef0f81124bcd78f08))
* **ingame-menu:** 支持新版布局纹理类型 ([0e8274b](https://github.com/qsy123-coder/JASM/commit/0e8274b74b866d6b2495aedb3b4a2b00a15bbbdb))
* **ingame-menu:** 支持给 Mod ini 补/移除 ASCII namespace ([98b7239](https://github.com/qsy123-coder/JASM/commit/98b72395a92395373fc722c2a898be7c5af1aba5))
* **ingame-menu:** 新增 DISABLED_ 路径过滤器 ([57487a7](https://github.com/qsy123-coder/JASM/commit/57487a771ab4e51ff4739abd8cee774f870af15a))
* **ingame-menu:** 新增参考样式深灰米色主题 ([2579b21](https://github.com/qsy123-coder/JASM/commit/2579b217881dc73ce73635a92445777e537ddb93))
* **ingame-menu:** 新增参考素材主题 ([a7541b3](https://github.com/qsy123-coder/JASM/commit/a7541b3519ff9812a662e4ee1c22eb22e6bc115f))
* **ingame-menu:** 新增变量引用字符集判定 ([9064574](https://github.com/qsy123-coder/JASM/commit/9064574e699067e87ffc84359b2d270436257958))
* **ingame-menu:** 新增命名空间改名与还原 ([ae29308](https://github.com/qsy123-coder/JASM/commit/ae29308a99c720ef563cc44943f2d0bc65b523e7))
* **ingame-menu:** 新增开关同步消息 ([2072f7c](https://github.com/qsy123-coder/JASM/commit/2072f7c299cb3bf716507dacbf5c1fb98b9832fc))
* **ingame-menu:** 新增滑块行类型 ([9225808](https://github.com/qsy123-coder/JASM/commit/9225808ad251ffc73742b9bd1877d7c19ce16204))
* **ingame-menu:** 新增菜单标签本地化规则 ([c869c22](https://github.com/qsy123-coder/JASM/commit/c869c2239ae2877ccea37ee12b646c99c1d8a714))
* **ingame-menu:** 新增行条/页签/竖栏/下划线纹理 ([882fccd](https://github.com/qsy123-coder/JASM/commit/882fccd54b0ddb7fa88579d4a0756189a668ba93))
* **ingame-menu:** 无 namespace 的 Mod 自动补 ASCII 命名空间 ([63ac055](https://github.com/qsy123-coder/JASM/commit/63ac0553d989ce2a330cf9bd21cad0ab840d9b0b))
* **ingame-menu:** 无 object_detected 的油光 Mod 也补菜单 ([e261c63](https://github.com/qsy123-coder/JASM/commit/e261c63fec603a49b4e5776a52c51ce110dfb4b9))
* **ingame-menu:** 渲染并拖动油光强度滑块 ([17d2e72](https://github.com/qsy123-coder/JASM/commit/17d2e721ff0b34bcd041cf5992e31b6648642aa7))
* **ingame-menu:** 生成前加载内置字体 ([471eec5](https://github.com/qsy123-coder/JASM/commit/471eec5636d7b4935fe783208b380b719cbea0cd))
* **ingame-menu:** 生成时拷贝参考 PNG 素材 ([ea7df17](https://github.com/qsy123-coder/JASM/commit/ea7df1786cf0a1b1f0a0377b9524f6fa420aef1d))
* **ingame-menu:** 生成菜单前改写非法命名空间 ([39d01fe](https://github.com/qsy123-coder/JASM/commit/39d01fe185af12490c5e9e0eb8751a1adcec910d))
* **ingame-menu:** 用角色 hash 替代全局 object_detected ([40b48e6](https://github.com/qsy123-coder/JASM/commit/40b48e6d881509766949ee3bb815e1bc92d24b21))
* **ingame-menu:** 画廊启用 Mod 后自动生成菜单 ([9bae30b](https://github.com/qsy123-coder/JASM/commit/9bae30b7ad70c80b1475812447b996bc7164bada))
* **ingame-menu:** 竖栏重置按钮恢复默认值 ([0592bd9](https://github.com/qsy123-coder/JASM/commit/0592bd9537b226dbbfa0ba871f4ad0bbc3c0f018))
* **ingame-menu:** 纹理配色按主题生成 ([987a6fe](https://github.com/qsy123-coder/JASM/commit/987a6fea59274103c1c095deaa63092412561883))
* **ingame-menu:** 网格启用 Mod 后自动生成菜单 ([c04d41a](https://github.com/qsy123-coder/JASM/commit/c04d41a86f3846101f4e03121caba60ba7394ce5))
* **ingame-menu:** 行保留原始标签 ([39754f3](https://github.com/qsy123-coder/JASM/commit/39754f3c998c2246f5203ffc9c3d5f1291fc0a87))
* **ingame-menu:** 行名称接入中英词表 ([8f893ba](https://github.com/qsy123-coder/JASM/commit/8f893bac638565cf1b484464fd8a3401935ed765))
* **ingame-menu:** 行增加稳定 Key ([c3f6474](https://github.com/qsy123-coder/JASM/commit/c3f6474773b576a93eb9be400b096552891e963c))
* **ingame-menu:** 补充 Handcurf/Inner/Vail 翻译 ([33e8860](https://github.com/qsy123-coder/JASM/commit/33e886069a01ebf250832ad88f0a54c501410b8f))
* **ingame-menu:** 补入尤诺 mod 标签翻译 ([7f01596](https://github.com/qsy123-coder/JASM/commit/7f015961b2a819309f083a91ce1e27ba7f704dcc))
* **ingame-menu:** 补入心月狐 mod 标签翻译 ([8c1a18c](https://github.com/qsy123-coder/JASM/commit/8c1a18cb41a57697a99e62d91a5ba4e5e9e93726))
* **ingame-menu:** 补入椿 mod 标签翻译 ([9844450](https://github.com/qsy123-coder/JASM/commit/98444503e4ae8bb5c761f852f7766618b699e831))
* **ingame-menu:** 补齐 Pluses/Lets 翻译 ([f1a5b0c](https://github.com/qsy123-coder/JASM/commit/f1a5b0c0e6061b1b4db8bc948820587ec3ff2b64))
* **ingame-menu:** 补齐千咲/爱弥斯/琳奈等标签翻译 ([fa14dbf](https://github.com/qsy123-coder/JASM/commit/fa14dbfd0a1d065e5052bd618bc73f03f6626227))
* **ingame-menu:** 解析 global 变量默认值 ([4a189df](https://github.com/qsy123-coder/JASM/commit/4a189df21089205700eb3bcd12914bf15b5990f1))
* **ingame-menu:** 解析跳过 DISABLED_ 文件 ([fc85a19](https://github.com/qsy123-coder/JASM/commit/fc85a1934206e3453327276666ce0892eea986f5))
* **ingame-menu:** 计算忽略 JASM namespace 的 ini 内容哈希 ([0bccefa](https://github.com/qsy123-coder/JASM/commit/0bccefa9cf115fe4eb889b0f15d45cb90d0fca48))
* **ingame-menu:** 记录循环变量默认值 ([7a7afc2](https://github.com/qsy123-coder/JASM/commit/7a7afc28368a69bafb43ba09a0abbdb3d8295388))
* **ingame-menu:** 设置增加参考素材目录 ([37c866c](https://github.com/qsy123-coder/JASM/commit/37c866cb80c011d28589014f61b4100dc31fc748))
* **ingame-menu:** 设置增加行布局与主题 ([892da87](https://github.com/qsy123-coder/JASM/commit/892da876e3f8f638a30bc009962654049b6f7f35))
* **ingame-menu:** 设置页主题选择 ([ac659a5](https://github.com/qsy123-coder/JASM/commit/ac659a5b696064843549d61b8e1172937bde70fb))
* **ingame-menu:** 设置页呼出键改为录制输入 ([1927cad](https://github.com/qsy123-coder/JASM/commit/1927cad17f95e99dfc2f0d75ac60d30b753972b5))
* **ingame-menu:** 设置页增加主题下拉 ([5ee4b3d](https://github.com/qsy123-coder/JASM/commit/5ee4b3d55b5571f1bfa521e656947aae189c3e89))
* **ingame-menu:** 设置页增加参考素材目录选择 ([32b3e6c](https://github.com/qsy123-coder/JASM/commit/32b3e6cd927346b8ef1ca093ccb4f563175241a1))
* **ingame-menu:** 设置页选择参考素材目录 ([6b1b304](https://github.com/qsy123-coder/JASM/commit/6b1b3047d0096f6e9ebf16e995861e429badae26))
* **ingame-menu:** 详情页增加自定义行按钮 ([1041da2](https://github.com/qsy123-coder/JASM/commit/1041da24c4eb10a56eeeb55fa0be107bba071793))
* **ingame-menu:** 详情页自定义菜单行 ([c84666a](https://github.com/qsy123-coder/JASM/commit/c84666af0163ad2f448d461235b53129b34825fc))
* **ingame-menu:** 资源支持引用 PNG 素材 ([7a8b3bc](https://github.com/qsy123-coder/JASM/commit/7a8b3bc9dd2b4f1551f3deddad6780cafa49e8f6))
* **ingame-menu:** 键盘导航/选中高亮/主题接入 ([861f7bf](https://github.com/qsy123-coder/JASM/commit/861f7bfca2eb0bf6bfed6230781892411c7f94e6))
* **ingame-menu:** 门控改用 present 标志并支持注入行 ([6f59b21](https://github.com/qsy123-coder/JASM/commit/6f59b213d9573a5fbe05589a3ff03bcdd5c06760))
* **ingame-menu:** 页签按选中态使用不同描边 ([48990d8](https://github.com/qsy123-coder/JASM/commit/48990d8b7572196feaba8b06f03b9180ec12a302))
* **ingame-menu:** 默认主题改为参考样式 ([c9dde0e](https://github.com/qsy123-coder/JASM/commit/c9dde0e4a0cc1fab139e4ba2811f312c1eb83ac2))
* **installer:** 支持 /NOLAUNCH=1 跳过自动启动 ([72c1c25](https://github.com/qsy123-coder/JASM/commit/72c1c2547dfb45ccaf78d2c8a3ade1474ed84609))
* **keybind:** KeySwap 项增加未保存标记 ([7b07a8e](https://github.com/qsy123-coder/JASM/commit/7b07a8e74262122bef6fc2ad5310f5192f840427))
* **keybind:** 处理按键录制回写 ([09562ae](https://github.com/qsy123-coder/JASM/commit/09562aecd6a6712d3c4d5e2d298c4b6b2971b2b7))
* **keybind:** 处理按键映射胶囊录制回写 ([e4ffd46](https://github.com/qsy123-coder/JASM/commit/e4ffd4675ac7eadab8fb7803eeb465734fc1d8e8))
* **keybind:** 实现按键胶囊的键盘/鼠标/手柄录制 ([6259e1c](https://github.com/qsy123-coder/JASM/commit/6259e1c660ff18511822d7d59d0e241a986fac69))
* **keybind:** 引入按键友好显示与录制辅助 ([b379d10](https://github.com/qsy123-coder/JASM/commit/b379d10382e911f51cba9708959e0ae6d072fb23))
* **keybind:** 引入按键表达式解析与互斥规则 ([6912ab3](https://github.com/qsy123-coder/JASM/commit/6912ab343415992df03b6cc812984475a704aedf))
* **keybind:** 按键映射改为 fork 同款 Expander + 按键胶囊布局 ([6da5730](https://github.com/qsy123-coder/JASM/commit/6da57301f7818f8349a83644545667d81110075f))
* **keybind:** 按键条目记录行号与原始表达式并支持属性通知 ([a4de830](https://github.com/qsy123-coder/JASM/commit/a4de8302c166a3f5d228d37c157b5224b2a44506))
* **keybind:** 新增可录制按键胶囊控件 ([d53a490](https://github.com/qsy123-coder/JASM/commit/d53a490caba31e3c352d1af7d0815a82ee5462d8))
* **keybind:** 新增按键回写 ini（保留注释/编码/换行） ([15c6d31](https://github.com/qsy123-coder/JASM/commit/15c6d315fb33f41871c26fbc4c11f48d99d268f4))
* **keybind:** 角色详情按键绑定改用按键胶囊 ([3308246](https://github.com/qsy123-coder/JASM/commit/330824623b1f2603c3c87b828ab4966874f28f83))
* **market:** 新增角色名归一化（路赫斯/陆赫斯合并、反虚化→UI、怪物→杂项） ([004631f](https://github.com/qsy123-coder/JASM/commit/004631f6bddb711f44ad39f6bb501903ccd9994b))
* **menu:** 新增 AllowWithExistingClickableMenu 选项 ([8175291](https://github.com/qsy123-coder/JASM/commit/8175291333c5567d6d4246972b95650780a19d50))
* **menu:** 滑块按上限归一化并渲染值文本，版本升到 35 ([a9a2f5f](https://github.com/qsy123-coder/JASM/commit/a9a2f5feac20455ac1028059a360f7ade3e65209))
* **menu:** 行模型支持滑块上限与循环值显示文本 ([8d1f235](https://github.com/qsy123-coder/JASM/commit/8d1f235988126008803b911a65f00aefb25fe60b))
* **oil-gloss:** 允许手动分组绕过发型 Mod 跳过 ([3fca202](https://github.com/qsy123-coder/JASM/commit/3fca2026647869c9810adf6c8cbfc9ab777ff9be))
* **oil-gloss:** 内置 KatFXMatcap 本体资源 ([e53cf67](https://github.com/qsy123-coder/JASM/commit/e53cf67d96b524c800268e0b89e01587c0b06ed0))
* **oil-gloss:** 加油光后自动生成菜单（含无 Key 段 Mod） ([e3b4dcc](https://github.com/qsy123-coder/JASM/commit/e3b4dcc8604bb2e0a200eb48e1346de530074771))
* **oil-gloss:** 启动时复位全局油光变量 ([f678bc4](https://github.com/qsy123-coder/JASM/commit/f678bc49114b9d0efadb9fa233bf304d4782ad24))
* **oil-gloss:** 启动时调用油光变量复位 ([44b7c5e](https://github.com/qsy123-coder/JASM/commit/44b7c5e99b7ca34f8a53f84ce44bc6b27796625d))
* **oil-gloss:** 头部区一律不包油光 ([523f4d5](https://github.com/qsy123-coder/JASM/commit/523f4d52e6e21d77a1cf4cbc20da080cf5ac85dc))
* **oil-gloss:** 强度上限与贴图变量常量，本体版本升到 3 ([3fc9d27](https://github.com/qsy123-coder/JASM/commit/3fc9d2768fff12affed14cd6aa03ea2de16e4405))
* **oil-gloss:** 强度读写上限改为 2.0 ([becced8](https://github.com/qsy123-coder/JASM/commit/becced8de0abb9592f9bc5de48a45bfe09e28b15))
* **oil-gloss:** 打开详情页时自动升级本体与旧补丁 ([e088e29](https://github.com/qsy123-coder/JASM/commit/e088e29216e8508e97143e4e4bcd95e0a108e24e))
* **oil-gloss:** 打补丁时记录已选网格分组 ([fdb00c6](https://github.com/qsy123-coder/JASM/commit/fdb00c6b066960e119e71e31af7ae5a782f689ad))
* **oil-gloss:** 扫描结果标记贴花等叠加网格 ([7a68cdd](https://github.com/qsy123-coder/JASM/commit/7a68cddb9d48d3cce2905a144c61d9a84c96f83c))
* **oil-gloss:** 扫描结果记录网格高度范围 ([a53583a](https://github.com/qsy123-coder/JASM/commit/a53583ab796e692744ece92351b3283f7eca2fa2))
* **oil-gloss:** 按索引区间排除头部与纯发型 Mod ([e58b118](https://github.com/qsy123-coder/JASM/commit/e58b118bf5e77108c019b3f6fdf7d25be886b7cf))
* **oil-gloss:** 按网格高度选身体并排除头部 ([d5f8593](https://github.com/qsy123-coder/JASM/commit/d5f85934893d4366d56af76dbbb94c99fea19859))
* **oil-gloss:** 支持全局强度与排除最大网格重打 ([a5985b0](https://github.com/qsy123-coder/JASM/commit/a5985b0b5db711af761b9dc06bf5274cb7c996c4))
* **oil-gloss:** 支持按自定义分组重打 ([0f4337b](https://github.com/qsy123-coder/JASM/commit/0f4337b2f031aad040c0711f1be27f7651e5bdee))
* **oil-gloss:** 支持逐块试亮与按记录恢复分组 ([705709a](https://github.com/qsy123-coder/JASM/commit/705709a89940014e10e96aa60c0a2cdcbe3e0698))
* **oil-gloss:** 新增 drawcall 扫描与自动分组 ([94a5a63](https://github.com/qsy123-coder/JASM/commit/94a5a63e7c8e8dc33b1a07280f3083a5a47c9a90))
* **oil-gloss:** 新增 F7 菜单油光三行 ([b1a5a1e](https://github.com/qsy123-coder/JASM/commit/b1a5a1e90e651806a868eea8b1f6e9bcf405c6c1))
* **oil-gloss:** 新增 ini 补丁、备份与撤销 ([f322dcd](https://github.com/qsy123-coder/JASM/commit/f322dcdb33df400f15a375466288d20a79d9ef1f))
* **oil-gloss:** 新增全局油光强度设置 ([8a71f7b](https://github.com/qsy123-coder/JASM/commit/8a71f7b7a8ebb208529f120764434f214007a118))
* **oil-gloss:** 新增开关表达式求值器 ([89bd2fc](https://github.com/qsy123-coder/JASM/commit/89bd2fca2d9ba2fd4c1f4d638280a3ceaafe01f7))
* **oil-gloss:** 新增本体复制与接管 ([d1c7a91](https://github.com/qsy123-coder/JASM/commit/d1c7a9197d67cffb45b1afc9b641bbec0f1d1d52))
* **oil-gloss:** 新增油光协议与状态模型 ([1202e3d](https://github.com/qsy123-coder/JASM/commit/1202e3d520bc7416985dd8454962786a64ad6f72))
* **oil-gloss:** 新增油光应用层服务 ([9ff148a](https://github.com/qsy123-coder/JASM/commit/9ff148ab67891db70a26aa7b16105a749e621a66))
* **oil-gloss:** 新补丁写入版本并公开清单写回 ([ee91f81](https://github.com/qsy123-coder/JASM/commit/ee91f817fd56b5ab0e45a87ff71f7387c032c415))
* **oil-gloss:** 旧版本体升级与清单补全 ([c950daf](https://github.com/qsy123-coder/JASM/commit/c950dafa42abedd6617fd5b5f856d622efe35db5))
* **oil-gloss:** 本体版本升到 4，物理键不再关闭油光 ([8524565](https://github.com/qsy123-coder/JASM/commit/8524565245015ced42f2cc2769c1713f93edc05a))
* **oil-gloss:** 注册油光服务 ([e28c15f](https://github.com/qsy123-coder/JASM/commit/e28c15f5c3c6af7e875b73032eab804393a1e98d))
* **oil-gloss:** 清单记录本体与补丁版本 ([bdf190f](https://github.com/qsy123-coder/JASM/commit/bdf190fdb20ae3c04b8d0b217bd55aefc60fe7b6))
* **oil-gloss:** 物理键强度上限提高到 2.0 ([0ab1f86](https://github.com/qsy123-coder/JASM/commit/0ab1f867d457d69a44725a9e27150a4172aab750))
* **oil-gloss:** 状态清单记录网格分组 ([c165b20](https://github.com/qsy123-coder/JASM/commit/c165b20ee0e7645c808f94af4e61b4d1ff2f97cc))
* **oil-gloss:** 精简详情页油光入口 ([beda6a4](https://github.com/qsy123-coder/JASM/commit/beda6a4a5d64c19634ac1f7e0ca8f3e0904f2c16))
* **oil-gloss:** 自动分组优先选默认可见网格 ([d524b69](https://github.com/qsy123-coder/JASM/commit/d524b693a02e0617d1c50fce489fe76ce39ac654))
* **oil-gloss:** 菜单新增油光贴图行并提高滑块上限 ([1da4303](https://github.com/qsy123-coder/JASM/commit/1da4303bad12c0c4749c3ff5607a99c4763a6ff3))
* **oil-gloss:** 菜单注入油光强度滑块行 ([45f9795](https://github.com/qsy123-coder/JASM/commit/45f979512939cbaf29e019f618083b126b4611e1))
* **oil-gloss:** 衣物油光默认关闭并新增强度变量 ([f7b0908](https://github.com/qsy123-coder/JASM/commit/f7b0908821fec299b2aa1d365b2f40596e8f245b))
* **oil-gloss:** 衣物组覆盖全部非身体可见网格 ([57ec570](https://github.com/qsy123-coder/JASM/commit/57ec57069cf85948f19bebcb98bb428af898ce59))
* **oil-gloss:** 补丁版本升到 3 以重打旧补丁 ([ae94593](https://github.com/qsy123-coder/JASM/commit/ae945933a9f665cac2366337b5ddfb2a6373212c))
* **oil-gloss:** 记录 drawcall 默认可见性 ([28f51f1](https://github.com/qsy123-coder/JASM/commit/28f51f1f19546238514cf78ffe6b8200834fab51))
* **oil-gloss:** 识别 BodyVersion 2 旧本体 ([d1d2e59](https://github.com/qsy123-coder/JASM/commit/d1d2e595a2eaea136d53e98c928ac57ce6e68198))
* **oil-gloss:** 识别 BodyVersion 3 旧本体 ([af63bf1](https://github.com/qsy123-coder/JASM/commit/af63bf1a5e5d448314c3873e2cb6ecd4d809ee4f))
* **oil-gloss:** 详情页强度滑块与自动刷新 ([e8ddc73](https://github.com/qsy123-coder/JASM/commit/e8ddc73bc001a16e5bbcbfb4b8c999ea57c01f0f))
* **oil-gloss:** 详情页手动调整油光分组 ([efdae7f](https://github.com/qsy123-coder/JASM/commit/efdae7f20b2794bb3ae1cad03ba45f0a88234c4c))
* **oil-gloss:** 详情页改为单个开关与逐块识别身体 ([b251a71](https://github.com/qsy123-coder/JASM/commit/b251a7198598f61c3540dedffd79bfde3aacc803))
* **oil-gloss:** 详情页油光入口与状态 ([6816843](https://github.com/qsy123-coder/JASM/commit/68168430cd776ee7878516a329eeb5ea9ca98397))
* **oil-gloss:** 详情页油光区块 ([c455a71](https://github.com/qsy123-coder/JASM/commit/c455a7174dcbfb0c0f1f3a3af1308c039237f0cf))
* **oil-gloss:** 详情页油光强度滑块与重打按钮 ([d752a21](https://github.com/qsy123-coder/JASM/commit/d752a213165636189cb480414fe4da7ee83f263d))
* **oil-gloss:** 读取网格高度识别身体与头部 ([c30aa64](https://github.com/qsy123-coder/JASM/commit/c30aa64318e5625ee96bbfe087d1e2ad8e7ac98a))
* **oil-gloss:** 调整分组按钮 ([65930b1](https://github.com/qsy123-coder/JASM/commit/65930b14cd43efeb9476effba9b52178a4e31127))
* **oil-gloss:** 逐块识别显示贴花标签 ([9e01e0f](https://github.com/qsy123-coder/JASM/commit/9e01e0f90f36c82b259ce33ba6c25780a938463e))
* **oil-gloss:** 逐块识别显示部位名 ([6bd7ec2](https://github.com/qsy123-coder/JASM/commit/6bd7ec29e732b11dc187989e6891d0e16d91f7b9))
* **overlay:** 每行添加或撤销油光 ([444f69b](https://github.com/qsy123-coder/JASM/commit/444f69b9ca3b426b8f0b0d3be197f9a800cbda74))
* **overlay:** 每行生成/打开菜单命令 ([d06aa27](https://github.com/qsy123-coder/JASM/commit/d06aa2738175e145108506f228801ccd162fbb2c))
* **overlay:** 油光操作后自动 F10 ([7478eee](https://github.com/qsy123-coder/JASM/commit/7478eeef3b74c5fdcac986e42bb4df1502d24b9b))
* **overlay:** 浮窗显示时转发游戏内菜单键 ([140d622](https://github.com/qsy123-coder/JASM/commit/140d6220bed77fcb0a72f769a912fe01562efbcf))
* **overlay:** 菜单键转发与初始化自愈 ([b07e37d](https://github.com/qsy123-coder/JASM/commit/b07e37ddab614be39af6c801ad42f602364d942c))
* **overlay:** 行内油光按钮状态与命令 ([cced83d](https://github.com/qsy123-coder/JASM/commit/cced83d1bea55af44e615e106fc347dfba9ad7d4))
* **overlay:** 行内菜单按钮、自动生成开关与隐藏 UHD 修复 ([da3269d](https://github.com/qsy123-coder/JASM/commit/da3269d6a271b099f2f27c30ab4bac1768a38c8a))
* **overlay:** 行内菜单按钮、菜单键提示与外部变更同步 ([3c5fc20](https://github.com/qsy123-coder/JASM/commit/3c5fc20fd0f3965a4a5fe6699565d26a1ec4789d))
* **overlay:** 行尾油光按钮 ([11ce779](https://github.com/qsy123-coder/JASM/commit/11ce779333ca4ba3142b31080afdcdb5169c251b))
* **release:** ????????????(2.36.3)([#23](https://github.com/qsy123-coder/JASM/issues/23)) ([810fea0](https://github.com/qsy123-coder/JASM/commit/810fea0c079b307f2f0b123d8c8811abedae03b7))
* **release:** 更新清单支持 installer 资产 ([b6eb34c](https://github.com/qsy123-coder/JASM/commit/b6eb34c06d89b4a9210165c1977b4af7419bc5c1))
* **restart:** 交接凭条支持失败时清除 ([b0bb588](https://github.com/qsy123-coder/JASM/commit/b0bb588c8bcb378f9d3283004cc99d1ba3d780bf))
* **settings:** 游戏数据同步增加下载进度状态 ([f2130f7](https://github.com/qsy123-coder/JASM/commit/f2130f770fe674ad4c8cdb2fa6ca38d48ea62e81))
* **settings:** 游戏数据同步显示下载进度条 ([d97b2c7](https://github.com/qsy123-coder/JASM/commit/d97b2c7d8d2131c1de18dfdb22724d68c6ae6c54))
* **sync:** 启动时自动检查并同步游戏数据 ([0889d87](https://github.com/qsy123-coder/JASM/commit/0889d87b6160b0300776d614d914cc0742f85501))
* **update:** 单文件版更新优先迁移到安装版 ([ed49d72](https://github.com/qsy123-coder/JASM/commit/ed49d72a715fe45140b70f65da189f6f5957b008))
* **update:** 新增 installer 资产类型 ([c316c07](https://github.com/qsy123-coder/JASM/commit/c316c0749efc211c7dbae384719ea84c83190e94))
* **WuWa:** 同步上游角色数据，新增莉莉与 9 个游戏内皮肤 ([430011c](https://github.com/qsy123-coder/JASM/commit/430011c9b6e5029250f7bcb53de6d851b3e31e56))
* **WuWa:** 同步上游角色数据并改造游戏数据同步（COS + 进度条） ([cb52214](https://github.com/qsy123-coder/JASM/commit/cb52214c3facef73f093b09f838f7c435fed06d2))
* **WuWa:** 同步中文角色名，新增莉莉等条目 ([2dfaf25](https://github.com/qsy123-coder/JASM/commit/2dfaf257e31be033fa84fe718883f3a19f1048c7))
* **WuWa:** 新增 Anna 与 Lucielle 角色清单条目 ([6f213b3](https://github.com/qsy123-coder/JASM/commit/6f213b3383044450277bb127dbafbe47157394fa))
* **WuWa:** 新增 Anna（安娜）角色头像图 ([5a1dbdd](https://github.com/qsy123-coder/JASM/commit/5a1dbddd68496082647f70d1471462ad27272370))
* **WuWa:** 新增 Lucielle（露希尔）角色头像图 ([ae25e81](https://github.com/qsy123-coder/JASM/commit/ae25e81bdaebe73f6151b40e7a6d62b1599ec217))
* **WuWa:** 添加游戏内皮肤图 CarlottaSplashingSummer.png ([66c4d9b](https://github.com/qsy123-coder/JASM/commit/66c4d9b7342080c3598de095c84dd9b6a27d718f))
* **WuWa:** 添加游戏内皮肤图 ChangliLaurelNymph.png ([595fb41](https://github.com/qsy123-coder/JASM/commit/595fb414755f7f8a5a982c9ebf6bc8bc9c91b3cf))
* **WuWa:** 添加游戏内皮肤图 ChisaPeachParfait.png ([3174caf](https://github.com/qsy123-coder/JASM/commit/3174caf71922ef9e5791558c14ecc4cdea3564c6))
* **WuWa:** 添加游戏内皮肤图 JinhsiPeachBlossom.png ([6e321d9](https://github.com/qsy123-coder/JASM/commit/6e321d97bb5984624180b498703df56ac43baaa8))
* **WuWa:** 添加游戏内皮肤图 LynaePeppermint.png ([00bbb9b](https://github.com/qsy123-coder/JASM/commit/00bbb9bef07d247bf1da7ece68e21a25d8d3dc54))
* **WuWa:** 添加游戏内皮肤图 MornyePlushDream.png ([10a5edf](https://github.com/qsy123-coder/JASM/commit/10a5edfc3b4b3d1bfb13d72f7e9f541b0e26dbb9))
* **WuWa:** 添加游戏内皮肤图 RoverPerpetualSpark.webp ([4618385](https://github.com/qsy123-coder/JASM/commit/4618385663b43e27964cc6f595ce86a0f5398417))
* **WuWa:** 添加游戏内皮肤图 SanhuaExorcisticAdjuration.png ([8d7d421](https://github.com/qsy123-coder/JASM/commit/8d7d42115fd28821c7dd139e147917ba772dd39b))
* **WuWa:** 添加游戏内皮肤图 ZaniDowntownRepose.webp ([4bf8d1e](https://github.com/qsy123-coder/JASM/commit/4bf8d1ecca0223b88abc640178db52e575f25b9a))
* **WuWa:** 添加莉莉（Lily）角色立绘 ([f38a523](https://github.com/qsy123-coder/JASM/commit/f38a5232eb6764db905f634b01be886d88e080a3))
* **WuWa:** 补上 Anna 与 Lucielle 的 zh-cn 显示名 ([adc7e97](https://github.com/qsy123-coder/JASM/commit/adc7e97a3aa7a80b8167512609eba89ac0353d64))


### Bug Fixes

* **apphost:** 关闭主程序 apphost 的 CET_COMPAT 标记 ([3e599f4](https://github.com/qsy123-coder/JASM/commit/3e599f4dc09a8b62a9d8c76ec5806fdf8b551afd))
* **build:** 同步 Wuwa Mod Fixer CLI 至 3.8.0（上游配置要求） ([c2f0da6](https://github.com/qsy123-coder/JASM/commit/c2f0da6e3aa596b5a578e17f9b80492424b1fe34))
* **fixer:** 槽位歧义默认按旧布局后移（shift） ([f079b6a](https://github.com/qsy123-coder/JASM/commit/f079b6ab3218e0791c4d8aad89cb99c6b413b6dd))
* **fixer:** 歧义槽位按旧布局整体后移 ([fa01129](https://github.com/qsy123-coder/JASM/commit/fa011297a6810c2fd47442cc4a6e73a2629ced75))
* **fixer:** 第二阶段改用 --shift-ids ([2291256](https://github.com/qsy123-coder/JASM/commit/2291256ed93fffc842f91044184debcc61a0a465))
* **Honkai:** 补上滑翔翼分类图标 ([b5c3b31](https://github.com/qsy123-coder/JASM/commit/b5c3b318471cba796e0093e22f757a2ee4e7f02a))
* **ingame-menu:** Mod 面板提示改为 F6 ([d4f8604](https://github.com/qsy123-coder/JASM/commit/d4f86041c04f516dabd89fb429b082d2385374a1))
* **ingame-menu:** Mod 面板提示改为 F7 ([df8a250](https://github.com/qsy123-coder/JASM/commit/df8a250d6c151239572be9b21eabf6ccee3d6156))
* **ingame-menu:** 作者已有可点击菜单时仍生成 JASM 菜单 ([d2df90d](https://github.com/qsy123-coder/JASM/commit/d2df90dbf09e1a9b2b507c2ada307e261aa80640))
* **ingame-menu:** 修复设置页路径选择器空引用 ([0e5d9d0](https://github.com/qsy123-coder/JASM/commit/0e5d9d0fca2c9adfce2eb18a757922f6cfc30448))
* **ingame-menu:** 内容哈希忽略命名空间改名 ([3dd306d](https://github.com/qsy123-coder/JASM/commit/3dd306dd3d1acac25a155920f19733de8a36b641))
* **ingame-menu:** 参考样式标签改用小号常规字重 ([15c5fb7](https://github.com/qsy123-coder/JASM/commit/15c5fb71a708152c54ddcc0bacd213ec077bd40a))
* **ingame-menu:** 启用油光的 Mod 视为有菜单行 ([69ccd2d](https://github.com/qsy123-coder/JASM/commit/69ccd2d23ea473a0e6bdb412555cc1620eb5034b))
* **ingame-menu:** 呼出键按当前角色门控并拉开标题间距 ([060b9e3](https://github.com/qsy123-coder/JASM/commit/060b9e3895df06a732bc345ec6d89892ee214e1b))
* **ingame-menu:** 呼出键改 cycle 脉冲 + Present 检测变化 ([d93bbf2](https://github.com/qsy123-coder/JASM/commit/d93bbf20d466b4ea6a779d3a4935ab8119548a54))
* **ingame-menu:** 呼出键改为 hold + 按下沿翻转 ([b04a913](https://github.com/qsy123-coder/JASM/commit/b04a91366544e1b6783c6e9b139aa68c98909e72))
* **ingame-menu:** 对话框级捕获按键，兼容菜单键 ([7d10e93](https://github.com/qsy123-coder/JASM/commit/7d10e93d7f67894d87cd44885c384b64c41c77fd))
* **ingame-menu:** 批量补齐自动重建旧版菜单 ([1a13e95](https://github.com/qsy123-coder/JASM/commit/1a13e951a7f31fce30695d31c3856ba6e1bd04a8))
* **ingame-menu:** 无 namespace 的多形态 Mod 按「文件 + 变量」去重 ([877125f](https://github.com/qsy123-coder/JASM/commit/877125f3488fcbc7e91547898d7621e52deccfc0))
* **ingame-menu:** 服务层默认呼出键改为 F6 ([aebcf45](https://github.com/qsy123-coder/JASM/commit/aebcf451ee1a366eaf6989687f2bf0396ac77cd7))
* **ingame-menu:** 服务层默认呼出键改为 F7 ([afde1f6](https://github.com/qsy123-coder/JASM/commit/afde1f68b51eb530e848fa6a2e641a1eacc00bb8))
* **ingame-menu:** 生成器升到 40 并更新头部说明 ([62e69da](https://github.com/qsy123-coder/JASM/commit/62e69da06937c2558b2eaa40521b9e1043f8cef3))
* **ingame-menu:** 生成器版本升到 38 并移除作者菜单跳过开关 ([ee519c8](https://github.com/qsy123-coder/JASM/commit/ee519c828ae8f27b96e28f4c77e02427510fe3e4))
* **ingame-menu:** 移除键盘导航，修复分页被重置 ([3ad807e](https://github.com/qsy123-coder/JASM/commit/3ad807ed33122d18c37d29141d3a324f289831dd))
* **ingame-menu:** 补齐门控 if 缺少的 endif ([70910d1](https://github.com/qsy123-coder/JASM/commit/70910d154404fd9010ed7afef3e16bc8e8d61e4d))
* **ingame-menu:** 设置页文案改为 F6 ([076fbde](https://github.com/qsy123-coder/JASM/commit/076fbde0777130b83b4354b4cdc76e4fc56f8215))
* **ingame-menu:** 设置页文案改为 F7 ([c1d234e](https://github.com/qsy123-coder/JASM/commit/c1d234e887835a5c21f5de974215491c7d802c20))
* **ingame-menu:** 设置页默认呼出键改为 F6 ([81fe902](https://github.com/qsy123-coder/JASM/commit/81fe902fb4b0eeea351422bd004a7e1b57b5febc))
* **ingame-menu:** 设置页默认呼出键改为 F7 ([07707fb](https://github.com/qsy123-coder/JASM/commit/07707fbceb94c99d097a047dadd931e14218ef28))
* **ingame-menu:** 设置默认呼出键改为 F6 ([cfcfb84](https://github.com/qsy123-coder/JASM/commit/cfcfb846daa85cb99d117f90f4b8cd5fc21c38f5))
* **ingame-menu:** 设置默认呼出键改为 F7 ([66b7b4d](https://github.com/qsy123-coder/JASM/commit/66b7b4d876cb6fdaea387b72478a34f4a095ceb2))
* **ingame-menu:** 门控按角色隔离并自检纹理写入 ([ca58864](https://github.com/qsy123-coder/JASM/commit/ca588643bad5d7ccbbe6a1b9a415167b004c22a8))
* **ingame-menu:** 门控改到 Present 自动归零 ([c9c0457](https://github.com/qsy123-coder/JASM/commit/c9c0457b4f715dd7af911ebb7bbd6c01b8f87068))
* **ingame-menu:** 门控过滤不可解析变量并把生成器升到 39 ([b432129](https://github.com/qsy123-coder/JASM/commit/b432129e4fbe26228987ff2c59107eb5a8393b03))
* **ingame-menu:** 非法命名空间不再写进表达式并清理旧菜单 ([d98558e](https://github.com/qsy123-coder/JASM/commit/d98558eeb5dfdbbbceb6248746adb6add0227d61))
* **ingame-menu:** 默认主题改为参考素材 ([654a765](https://github.com/qsy123-coder/JASM/commit/654a76518556e29e92c2ddefb6aa1b59933a5e57))
* **ingame-menu:** 默认呼出键 F8 改为 F6 ([a3f03ae](https://github.com/qsy123-coder/JASM/commit/a3f03aee852a967b65b0493f782becbb4fb58cac))
* **ingame-menu:** 默认呼出键改为 F7（F6 被 WWMI 占用） ([5809c40](https://github.com/qsy123-coder/JASM/commit/5809c40d5367101b49376f7ea62a90eefab432ca))
* **ingame-menu:** 鼠标命中改用 cursor_screen_x/y ([d53488a](https://github.com/qsy123-coder/JASM/commit/d53488a9906ad82c02d971d32b804f302a59276b))
* **installer:** 使用仓库内置的简体中文语言文件 ([4038754](https://github.com/qsy123-coder/JASM/commit/403875478d8dd9f336ad5eea3b4e1866c3bfa63b))
* **installer:** 支持用户级 Inno Setup 安装路径 ([3c6423e](https://github.com/qsy123-coder/JASM/commit/3c6423eea734ab67767718ca553c7d32edcdc095))
* **market:** 分类计数按归一化后的角色名合并 ([2a19c6b](https://github.com/qsy123-coder/JASM/commit/2a19c6bf4e8522765d360d777019beae9977cc87))
* **market:** 复制网盘链接首次失败时重试 ([b33a118](https://github.com/qsy123-coder/JASM/commit/b33a118c44310e23ab98ea3da89651a6a5631582))
* **market:** 快照查询按归一化角色名匹配 ([7f8a867](https://github.com/qsy123-coder/JASM/commit/7f8a867c91664e4261f0dbb4bf64d6669a1da656))
* **market:** 线上查询展开角色别名并补全分类头像映射 ([6c422a2](https://github.com/qsy123-coder/JASM/commit/6c422a233bef0ec2407e4275e3b5fe51e336c9e7))
* **menu:** 允许油光在作者已有可点击菜单时仍生成 ([2d40faf](https://github.com/qsy123-coder/JASM/commit/2d40fafcea3ec615efd3c454c4ace09af2b020d6))
* **mod-list:** 外部删除/改名时按大小写不敏感路径匹配 ([c9f567d](https://github.com/qsy123-coder/JASM/commit/c9f567d48471ad52ff8be4c3b82149f51d61fe4d))
* **modenv:** 启动器负载不全时不拉起启动器 ([4012901](https://github.com/qsy123-coder/JASM/commit/4012901f168615f215f60b788c759534ae284f16))
* **modenv:** 按导入表检查 XXMI 启动器的 PyAV 负载 ([29bf4a5](https://github.com/qsy123-coder/JASM/commit/29bf4a5d959386f919b0503d2017c90daf679617))
* **modenv:** 装启动器时整包替换 Resources\Bin ([210a55f](https://github.com/qsy123-coder/JASM/commit/210a55fbff0e2d54ccf76761ca7250f69d154962))
* **modenv:** 预检查把启动器负载不全判为需修复 ([e04f4a5](https://github.com/qsy123-coder/JASM/commit/e04f4a5dbb1da772e6777bf1d6fa31c5d5bcc6fd))
* **oil-gloss:** * 只切贴图、- 最低 0.2 ([7551c43](https://github.com/qsy123-coder/JASM/commit/7551c43f08b058774a82e10809072ab4d7c77411))
* **oil-gloss:** 修正 if/endif 条件追踪并取消发型名跳过 ([ecda73f](https://github.com/qsy123-coder/JASM/commit/ecda73f614427990d96a13b70454f96944fa6728))
* **oil-gloss:** 允许只包衣物分组 ([a93d952](https://github.com/qsy123-coder/JASM/commit/a93d9524f5ef8bd69d912fe88f38fac26e04d70d))
* **oil-gloss:** 先校验选择再撤销旧补丁 ([bcc11a8](https://github.com/qsy123-coder/JASM/commit/bcc11a84263adba9d198bb29f01315c14da7477d))
* **oil-gloss:** 全部不包时关闭油光 ([261e007](https://github.com/qsy123-coder/JASM/commit/261e007145cb5b0ce4fd2364037aac6216a7377d))
* **oil-gloss:** 到头顶的长发块永远不包油光 ([26f479f](https://github.com/qsy123-coder/JASM/commit/26f479f5288168ade9fa1452841bbeb8cade9e39))
* **oil-gloss:** 发型 Mod 整包跳过油光 ([fa7a1c6](https://github.com/qsy123-coder/JASM/commit/fa7a1c6898540d99e1b2594944a5617d2045a37f))
* **oil-gloss:** 取消按索引区间猜头部 ([fce83bf](https://github.com/qsy123-coder/JASM/commit/fce83bf57487c55d9f587d12729dc6833a4299ec))
* **oil-gloss:** 只包 Component3+ 并排除头部关键词 ([a27946f](https://github.com/qsy123-coder/JASM/commit/a27946f1977d91adbedbbfebfd091c1a0cc93c5e))
* **oil-gloss:** 回退身体组扩张，避免误包材质 ([41a566f](https://github.com/qsy123-coder/JASM/commit/41a566f82c7e9a95cbfdfe3809d4f41d2064edf3))
* **oil-gloss:** 复位被原版热键关成 0 的油光变量 ([ab382b3](https://github.com/qsy123-coder/JASM/commit/ab382b301e5c56016e80f7c478d0932050e4aec2))
* **oil-gloss:** 头发部位提示同步新规则 ([68e01c6](https://github.com/qsy123-coder/JASM/commit/68e01c6ba2d4ad46b8eff9f6256d2444a3ffa21b))
* **oil-gloss:** 头部关键词改为逐 drawcall 判断 ([d620ffc](https://github.com/qsy123-coder/JASM/commit/d620ffcaad34a01b5d269d54c35ccc3b54b8384e))
* **oil-gloss:** 按完整表达式求值可见性 ([d7f98d5](https://github.com/qsy123-coder/JASM/commit/d7f98d5b938c8dc4b6a4c1d11c7c7268bd472b3c))
* **oil-gloss:** 按组件约定排除头部并将 body 变体并入身体组 ([55b8d10](https://github.com/qsy123-coder/JASM/commit/55b8d10948686c94fda75167517d08fb42e78fef))
* **oil-gloss:** 撤销后移除只剩油光行的空菜单 ([c6788ba](https://github.com/qsy123-coder/JASM/commit/c6788bae773adfa2bb446a14d2beec030519dade))
* **oil-gloss:** 撤销哈希兼容包含 namespace 的旧清单 ([8f6457c](https://github.com/qsy123-coder/JASM/commit/8f6457c98656c704ab5cc26e19f48540715ad889))
* **oil-gloss:** 撤销时忽略菜单补的 namespace ([13ba811](https://github.com/qsy123-coder/JASM/commit/13ba811362644f7979f4362b08560d114a11b693))
* **oil-gloss:** 撤销油光后清理作者菜单旁的第二份菜单 ([654c7e0](https://github.com/qsy123-coder/JASM/commit/654c7e053cfed1d7fd44843408ea9ada84cf66d2))
* **oil-gloss:** 旧补丁升级回写清单失败不抛到 UI ([a763fcb](https://github.com/qsy123-coder/JASM/commit/a763fcb0278840e411769026324353759ad9ca34))
* **oil-gloss:** 有油光时强制生成 JASM 菜单 ([97472c9](https://github.com/qsy123-coder/JASM/commit/97472c93fbbbd1f36e75d7056466798d699d2bdb))
* **oil-gloss:** 本体不再替换 ps-t0，避免头发衣物偏色 ([bc3dba8](https://github.com/qsy123-coder/JASM/commit/bc3dba82c0373a0d97d9e3ab64a37e0b3340acbe))
* **oil-gloss:** 本体哈希读取失败时按非 JASM 本体处理 ([9c2ef94](https://github.com/qsy123-coder/JASM/commit/9c2ef94f6a475337d3a9730bd6fcd69668390418))
* **oil-gloss:** 游戏占用本体文件时撤销仍应成功 ([7e3f9d4](https://github.com/qsy123-coder/JASM/commit/7e3f9d43313d207732aada4a6d56daab746b2927))
* **oil-gloss:** 补上缺失的 ResourceEmpty_Normal 定义 ([fb4c1cc](https://github.com/qsy123-coder/JASM/commit/fb4c1cc834e3da796de7917ae59b04b6e467b4b0))
* **oil-gloss:** 身体组包含所有跨下半身的网格 ([866e89e](https://github.com/qsy123-coder/JASM/commit/866e89e9f15dcf0448459beb5564448a4920c794))
* **oil-gloss:** 部位标签识别组件排除与 body 命名 ([865d4b6](https://github.com/qsy123-coder/JASM/commit/865d4b6a6c2c8e38cf1ed595bd7b7a5b1ec43a88))
* **oil-gloss:** 重打补丁时复位分组开关 ([df15a5b](https://github.com/qsy123-coder/JASM/commit/df15a5b2c9ba2b106300c11a01664fedadb57dff))
* **oil-gloss:** 默认不包手套网格，修复手臂金属反光 ([4e78a19](https://github.com/qsy123-coder/JASM/commit/4e78a196e4c212c6fb9842e2d6794d0daac83410))
* **oil-gloss:** 默认排除贴花与眼睛等叠加网格 ([e0fea0e](https://github.com/qsy123-coder/JASM/commit/e0fea0ef308eddf5e05288d4f0d81ade295566bc))
* **overlay:** 初始化失败时提示真实原因 ([2ed3604](https://github.com/qsy123-coder/JASM/commit/2ed360429f5a0c65399b625db102b3389a59186d))
* **overview:** OnNavigatedTo 重置筛选/排序/预设与事件订阅 ([20dd07e](https://github.com/qsy123-coder/JASM/commit/20dd07eda31e07219569c26242a2d29f0e3d83f2))
* **overview:** 属性图标初始化改为幂等，避免页面缓存后重复追加 ([a615ff0](https://github.com/qsy123-coder/JASM/commit/a615ff06181e72a9abdd651029b4c8b5f4803355))
* **release:** 打包前校验产物不带 CET_COMPAT 标记 ([eb5855b](https://github.com/qsy123-coder/JASM/commit/eb5855b3a25e8edf9d8c6604106a6182ee5328f6))
* **release:** 移除配置不支持的 changelog-types ([25d81a6](https://github.com/qsy123-coder/JASM/commit/25d81a647d1c82057dfacbda5fc29a902e3b49ad))
* **restart:** 重启前写交接凭条并兜住 AppInstance.Restart 异常 ([9f34dda](https://github.com/qsy123-coder/JASM/commit/9f34dda25d09a389e4beed75a1d8c6f727a73115))
* **sync:** 游戏数据同步成功后自动重启应用 ([084b8a6](https://github.com/qsy123-coder/JASM/commit/084b8a65228fbdb9aa41f736767f36abe4127e52))
* **ui:** 生成菜单状态不再返回作者菜单跳过 ([8d36b79](https://github.com/qsy123-coder/JASM/commit/8d36b79d306d0fa351323fce8787354ff4cdc1c2))
* **updater:** 关闭更新器 apphost 的 CET_COMPAT 标记 ([356ef19](https://github.com/qsy123-coder/JASM/commit/356ef19a3190562b1455960baf97c873d03b2832))
* **updater:** 更新完成后自动启动 JASM ([626472f](https://github.com/qsy123-coder/JASM/commit/626472f619b0700f102c6bc39527805bfce471ff))
* **update:** 避免安装包被识别为 folder 包 ([a6ad378](https://github.com/qsy123-coder/JASM/commit/a6ad378260254a4ea38e92846a118d8234f84eb6))
* **window:** 窗口激活后再恢复尺寸并正确恢复最大化 ([12b4464](https://github.com/qsy123-coder/JASM/commit/12b4464722edcc1ed826f18f2e3049bd4c1e94f3))
* **ZZZ:** 补上滑翔翼分类图标 ([5172e85](https://github.com/qsy123-coder/JASM/commit/5172e8576be4f28aae6af101f792efd96f3d41b1))


### Performance Improvements

* **detail:** 按键绑定解析日志降到 Debug/Verbose ([6fbfa58](https://github.com/qsy123-coder/JASM/commit/6fbfa58a8f0746ce98331b823a49eb361eda0e1c))
* **logging:** Serilog 文件 sink 改为缓冲写盘 ([4b70dfb](https://github.com/qsy123-coder/JASM/commit/4b70dfb7807c48521c540dcda2920250b63f7a19))
* **market:** 滚动时合并懒加载并按卡片宽度解码预览图 ([292fcb6](https://github.com/qsy123-coder/JASM/commit/292fcb68895473363a9c7ed99bb3d5a5749a2e7f))
* **nav:** 角色列表页启用导航缓存，避免每次点击重建 600ms ([5b16c2d](https://github.com/qsy123-coder/JASM/commit/5b16c2d76fb51dab9b1670b4c9dbe1d923d9e380))
* **nav:** 记录角色列表初始化耗时 ([aa1f04a](https://github.com/qsy123-coder/JASM/commit/aa1f04a6f5acc5dc9c0dce060175f7fbc58b4a5e))
* **nav:** 记录页面构造与 OnNavigatedTo 同步耗时 ([8fed8f1](https://github.com/qsy123-coder/JASM/commit/8fed8f123c1f9d78e3531ca7045c653b01bafefc))
* **startup:** 进程管理器初始化移到后台 ([ef68873](https://github.com/qsy123-coder/JASM/commit/ef68873f726979f3d1d0b56ecdf4ceedabbd5652))
* **watcher:** 限制 FileSystemWatcher 错误日志并在出错后延迟重建 ([c3409fa](https://github.com/qsy123-coder/JASM/commit/c3409facfb1d7cb86b6bc90a3afc9046137d9358))


### Miscellaneous Chores

* release 2.36.2 ([d0692d8](https://github.com/qsy123-coder/JASM/commit/d0692d8a169d574df756f13487eeeb005ffefa5d))
* **release:** bump to 2.36.3 ([7784c10](https://github.com/qsy123-coder/JASM/commit/7784c1018c5c5d0cce3b560d0f2bd0d14c141871))

## [2.36.3](https://github.com/qsy123-coder/JASM/compare/v2.36.2...v2.36.3) (2026-11-23)


### Features

* **installer:** 支持 /NOLAUNCH=1 跳过自动启动 ([72c1c25](https://github.com/qsy123-coder/JASM/commit/72c1c2547dfb45ccaf78d2c8a3ade1474ed84609))
* **release:** ????????????(2.36.3)([#23](https://github.com/qsy123-coder/JASM/issues/23)) ([810fea0](https://github.com/qsy123-coder/JASM/commit/810fea0c079b307f2f0b123d8c8811abedae03b7))
* **release:** 更新清单支持 installer 资产 ([b6eb34c](https://github.com/qsy123-coder/JASM/commit/b6eb34c06d89b4a9210165c1977b4af7419bc5c1))
* **update:** 单文件版更新优先迁移到安装版 ([ed49d72](https://github.com/qsy123-coder/JASM/commit/ed49d72a715fe45140b70f65da189f6f5957b008))
* **update:** 新增 installer 资产类型 ([c316c07](https://github.com/qsy123-coder/JASM/commit/c316c0749efc211c7dbae384719ea84c83190e94))


### Bug Fixes

* **installer:** 使用仓库内置的简体中文语言文件 ([4038754](https://github.com/qsy123-coder/JASM/commit/403875478d8dd9f336ad5eea3b4e1866c3bfa63b))
* **installer:** 支持用户级 Inno Setup 安装路径 ([3c6423e](https://github.com/qsy123-coder/JASM/commit/3c6423eea734ab67767718ca553c7d32edcdc095))
* **update:** 避免安装包被识别为 folder 包 ([a6ad378](https://github.com/qsy123-coder/JASM/commit/a6ad378260254a4ea38e92846a118d8234f84eb6))


### Miscellaneous Chores

* **release:** bump to 2.36.3 ([7784c10](https://github.com/qsy123-coder/JASM/commit/7784c1018c5c5d0cce3b560d0f2bd0d14c141871))

## [2.36.2](https://github.com/qsy123-coder/JASM/compare/v2.36.1...v2.36.2) (2026-11-13)


### Features

* **data-sync:** 游戏数据同步改走 COS 清单，流式下载并校验 SHA-256，串行化同步避免并发重载 ([d1cab13](https://github.com/qsy123-coder/JASM/commit/d1cab13781e9406230c1ae1f953c9e4e8cfd4b93))
* **settings:** 游戏数据同步增加下载进度状态 ([f2130f7](https://github.com/qsy123-coder/JASM/commit/f2130f770fe674ad4c8cdb2fa6ca38d48ea62e81))
* **settings:** 游戏数据同步显示下载进度条 ([d97b2c7](https://github.com/qsy123-coder/JASM/commit/d97b2c7d8d2131c1de18dfdb22724d68c6ae6c54))
* **WuWa:** 同步上游角色数据，新增莉莉与 9 个游戏内皮肤 ([430011c](https://github.com/qsy123-coder/JASM/commit/430011c9b6e5029250f7bcb53de6d851b3e31e56))
* **WuWa:** 同步上游角色数据并改造游戏数据同步（COS + 进度条） ([cb52214](https://github.com/qsy123-coder/JASM/commit/cb52214c3facef73f093b09f838f7c435fed06d2))
* **WuWa:** 同步中文角色名，新增莉莉等条目 ([2dfaf25](https://github.com/qsy123-coder/JASM/commit/2dfaf257e31be033fa84fe718883f3a19f1048c7))
* **WuWa:** 添加游戏内皮肤图 CarlottaSplashingSummer.png ([66c4d9b](https://github.com/qsy123-coder/JASM/commit/66c4d9b7342080c3598de095c84dd9b6a27d718f))
* **WuWa:** 添加游戏内皮肤图 ChangliLaurelNymph.png ([595fb41](https://github.com/qsy123-coder/JASM/commit/595fb414755f7f8a5a982c9ebf6bc8bc9c91b3cf))
* **WuWa:** 添加游戏内皮肤图 ChisaPeachParfait.png ([3174caf](https://github.com/qsy123-coder/JASM/commit/3174caf71922ef9e5791558c14ecc4cdea3564c6))
* **WuWa:** 添加游戏内皮肤图 JinhsiPeachBlossom.png ([6e321d9](https://github.com/qsy123-coder/JASM/commit/6e321d97bb5984624180b498703df56ac43baaa8))
* **WuWa:** 添加游戏内皮肤图 LynaePeppermint.png ([00bbb9b](https://github.com/qsy123-coder/JASM/commit/00bbb9bef07d247bf1da7ece68e21a25d8d3dc54))
* **WuWa:** 添加游戏内皮肤图 MornyePlushDream.png ([10a5edf](https://github.com/qsy123-coder/JASM/commit/10a5edfc3b4b3d1bfb13d72f7e9f541b0e26dbb9))
* **WuWa:** 添加游戏内皮肤图 RoverPerpetualSpark.webp ([4618385](https://github.com/qsy123-coder/JASM/commit/4618385663b43e27964cc6f595ce86a0f5398417))
* **WuWa:** 添加游戏内皮肤图 SanhuaExorcisticAdjuration.png ([8d7d421](https://github.com/qsy123-coder/JASM/commit/8d7d42115fd28821c7dd139e147917ba772dd39b))
* **WuWa:** 添加游戏内皮肤图 ZaniDowntownRepose.webp ([4bf8d1e](https://github.com/qsy123-coder/JASM/commit/4bf8d1ecca0223b88abc640178db52e575f25b9a))
* **WuWa:** 添加莉莉（Lily）角色立绘 ([f38a523](https://github.com/qsy123-coder/JASM/commit/f38a5232eb6764db905f634b01be886d88e080a3))


### Miscellaneous Chores

* release 2.36.2 ([d0692d8](https://github.com/qsy123-coder/JASM/commit/d0692d8a169d574df756f13487eeeb005ffefa5d))

## [2.36.1](https://github.com/qsy123-coder/JASM/compare/v2.36.0...v2.36.1) (2026-11-10)


### Features

* **ingame-menu:** 生成菜单前把作者的非法命名空间改写成 ASCII 安全名，心月狐等 Mod 恢复按键菜单 ([39d01fe](https://github.com/qsy123-coder/JASM/commit/39d01fe185af12490c5e9e0eb8751a1adcec910d))
* **ingame-menu:** 新增变量引用合法性判定 ([9064574](https://github.com/qsy123-coder/JASM/commit/9064574e699067e87ffc84359b2d270436257958))

### Bug Fixes

* **ingame-menu:** 门控不再因命名空间连字符写成语法错误而「永远在场」（修复按 F7 连带打开别的角色菜单） ([d98558e](https://github.com/qsy123-coder/JASM/commit/d98558eeb5dfdbbbceb6248746adb6add0227d61))
* **ingame-menu:** 内容哈希忽略命名空间改名，撤销油光不会误判为冲突 ([3dd306d](https://github.com/qsy123-coder/JASM/commit/3dd306dd3d1acac25a155920f19733de8a36b641))
* **ingame-menu:** 作者已有可点击菜单时仍生成 JASM 菜单 ([d2df90d](https://github.com/qsy123-coder/JASM/commit/d2df90dbf09e1a9b2b507c2ada307e261aa80640))
* **apphost:** 关闭主程序 / 更新器的 CET_COMPAT 标记，修复部分 Windows 10 双击无反应 ([3e599f4](https://github.com/qsy123-coder/JASM/commit/3e599f4dc09a8b62a9d8c76ec5806fdf8b551afd), [356ef19](https://github.com/qsy123-coder/JASM/commit/356ef19a3190562b1455960baf97c873d03b2832))
* **modenv:** 按导入表检查 XXMI 启动器负载，负载不全时整包替换 ([29bf4a5](https://github.com/qsy123-coder/JASM/commit/29bf4a5d959386f919b0503d2017c90daf679617), [4012901](https://github.com/qsy123-coder/JASM/commit/4012901f168615f215f60b788c759534ae284f16))
* **release:** 打包前校验产物不带 CET_COMPAT 标记 ([eb5855b](https://github.com/qsy123-coder/JASM/commit/eb5855b3a25e8edf9d8c6604106a6182ee5328f6))

## [2.36.0](https://github.com/qsy123-coder/JASM/compare/jasm-v2.35.1...jasm-v2.36.0) (2026-11-09)


### Features

* **3dmigoto:** 支持写入全局变量 ([638696a](https://github.com/qsy123-coder/JASM/commit/638696a754e8fe2bf04b3cc71f560679241d101a))
* **core:** 新增读取 d3dx_user.ini 全局变量 ([7dc8fa9](https://github.com/qsy123-coder/JASM/commit/7dc8fa9103b4611b6672d94e030880eb9f72e185))
* **core:** 映射 DLL 就绪事件名契约 ([6914f96](https://github.com/qsy123-coder/JASM/commit/6914f967410245083986c1d0e6519869337af88a))
* **elevator:** 等映射 DLL 就绪事件再恢复主线程 ([a9efb57](https://github.com/qsy123-coder/JASM/commit/a9efb57ed299f7954f11d16ccac97fb0719948b4))
* **ingame-menu:** GDI 文字转纹理 ([e3d8fe7](https://github.com/qsy123-coder/JASM/commit/e3d8fe77f07918f5b56c2e8556a89e6ff3815ddb))
* **ingame-menu:** ini 编码探测支持 UTF-8/UTF-16/GB18030 ([66c4799](https://github.com/qsy123-coder/JASM/commit/66c47990693189f0565e73762bf65b2fff496cea))
* **ingame-menu:** manifest 记录原始标签 ([2c6ecbe](https://github.com/qsy123-coder/JASM/commit/2c6ecbed4f83824156939249d3ca3b7cf6ad4aa9))
* **ingame-menu:** 传递参考素材目录 ([f335eff](https://github.com/qsy123-coder/JASM/commit/f335effb101f4d2a5ff730dbd991ac1e5202fe92))
* **ingame-menu:** 传递行布局与主题 ([defd6a1](https://github.com/qsy123-coder/JASM/commit/defd6a13590076298042fdf64171ca77255cdb36))
* **ingame-menu:** 作者菜单检测跳过 DISABLED_ 文件 ([75eb3e9](https://github.com/qsy123-coder/JASM/commit/75eb3e9f054e25178a27550b9319e4e16d64e692))
* **ingame-menu:** 使用随包分发的字体 ([2869004](https://github.com/qsy123-coder/JASM/commit/2869004cabcbf64ff9703f116f3d225d57c3a78e))
* **ingame-menu:** 值显示序号总数并右对齐 ([e72a874](https://github.com/qsy123-coder/JASM/commit/e72a8742b98bbc8df0f9ab55d7a0eb077dd4af41))
* **ingame-menu:** 写出未压缩 BGRA DDS ([d7cfb18](https://github.com/qsy123-coder/JASM/commit/d7cfb1826155c68d59f3a7471c79312cd1ffd8ad))
* **ingame-menu:** 参考样式整体缩小 ([537c758](https://github.com/qsy123-coder/JASM/commit/537c758c0514fbfe82e1a88ca445a348f93fa717))
* **ingame-menu:** 参考素材主题按截图尺寸布局 ([0ad7e34](https://github.com/qsy123-coder/JASM/commit/0ad7e3462f67fc97e8bf7f636c5ee24e6ae78d0a))
* **ingame-menu:** 启动后台补齐菜单 ([d183776](https://github.com/qsy123-coder/JASM/commit/d1837760bf21d47c75f19058bbf1d7b26141948c))
* **ingame-menu:** 启用即生成、全量补齐与油光行注入 ([932b42a](https://github.com/qsy123-coder/JASM/commit/932b42acdbd1a7b4b600974f241db1f2b423e2cb))
* **ingame-menu:** 呼出键录制使用反向键名映射 ([3747929](https://github.com/qsy123-coder/JASM/commit/3747929ca15f830179e7b98e9dd3ba794fd2f039))
* **ingame-menu:** 增加三套自绘菜单主题 ([87036a3](https://github.com/qsy123-coder/JASM/commit/87036a35f38b6f467e76f805245f8e07490d2310))
* **ingame-menu:** 增加整块深色背板 ([4522c4a](https://github.com/qsy123-coder/JASM/commit/4522c4a61754628c1da8da2a68b7f0d8ca5e4e90))
* **ingame-menu:** 多形态行共用槽位，非当前形态不显示 ([5a9089f](https://github.com/qsy123-coder/JASM/commit/5a9089f833c49fffb03c73f38f9b19c278ee2959))
* **ingame-menu:** 字体路径选项并升到 v26 ([7b5d82f](https://github.com/qsy123-coder/JASM/commit/7b5d82f7e0df07ee3b85097c6abe5df6d963140d))
* **ingame-menu:** 安装后按开关自动生成菜单 ([2236759](https://github.com/qsy123-coder/JASM/commit/2236759c955c1f822c36159fe2a2f8185af5d63a))
* **ingame-menu:** 安装后自动生成菜单开关 ([b810eca](https://github.com/qsy123-coder/JASM/commit/b810eca97ab2e42fdda7b6acdffbc7a228fe568d))
* **ingame-menu:** 安装后自动生成菜单开关 ([4170e8b](https://github.com/qsy123-coder/JASM/commit/4170e8bd63affdce482eb3950161768820cb4203))
* **ingame-menu:** 安装向导启用后生成菜单 ([74fbab1](https://github.com/qsy123-coder/JASM/commit/74fbab10cd27a3915024a180e4e087f40339866d))
* **ingame-menu:** 安装完成后生成菜单 ([530d196](https://github.com/qsy123-coder/JASM/commit/530d19642b47295a40b290a61ba81c9e3801494a))
* **ingame-menu:** 左右修饰键与反向 ini 键名映射 ([9420d7d](https://github.com/qsy123-coder/JASM/commit/9420d7dc02fcca02b1ed2ddf93aefbf2505d3d1d))
* **ingame-menu:** 应用行顺序隐藏与主题 ([5c23464](https://github.com/qsy123-coder/JASM/commit/5c23464582d3c1a74c52f233c3a84becc262754c))
* **ingame-menu:** 开关保存与两处同步 ([4ab1a91](https://github.com/qsy123-coder/JASM/commit/4ab1a91fd5c19caa7b88f4bfb600e323911f85d4))
* **ingame-menu:** 录制呼出键并拒绝被占用的 F 键 ([f81e8b2](https://github.com/qsy123-coder/JASM/commit/f81e8b22de282811e3efe0145bc25a0c6e0ccc4a))
* **ingame-menu:** 按 ini 收集形态门控变量 ([9fd64cf](https://github.com/qsy123-coder/JASM/commit/9fd64cf3e1f03cc66e397c929c82e6b041e3361b))
* **ingame-menu:** 按全屏截图比例调整参考布局尺寸 ([4546864](https://github.com/qsy123-coder/JASM/commit/45468643e9b1d199c8dd3012e24fbb1d6529493c))
* **ingame-menu:** 按截图重做菜单布局（标题/页签/竖栏/行/底部说明） ([5c6d084](https://github.com/qsy123-coder/JASM/commit/5c6d08448a4804f891817df6f90167572755a94b))
* **ingame-menu:** 按生成器版本判断菜单是否过期 ([35522d7](https://github.com/qsy123-coder/JASM/commit/35522d78a14300ff52b6445f1ee8c7c45369a414))
* **ingame-menu:** 提取角色模型 hash 用于逐角色门控 ([60e20ee](https://github.com/qsy123-coder/JASM/commit/60e20eeb6938b87e82b333d7464e911d19095cf2))
* **ingame-menu:** 支持内置字体并按 3 倍超采样渲染 ([b96d157](https://github.com/qsy123-coder/JASM/commit/b96d1571b8e865d142db04bef0f81124bcd78f08))
* **ingame-menu:** 支持新版布局纹理类型 ([0e8274b](https://github.com/qsy123-coder/JASM/commit/0e8274b74b866d6b2495aedb3b4a2b00a15bbbdb))
* **ingame-menu:** 支持给 Mod ini 补/移除 ASCII namespace ([98b7239](https://github.com/qsy123-coder/JASM/commit/98b72395a92395373fc722c2a898be7c5af1aba5))
* **ingame-menu:** 新增 DISABLED_ 路径过滤器 ([57487a7](https://github.com/qsy123-coder/JASM/commit/57487a771ab4e51ff4739abd8cee774f870af15a))
* **ingame-menu:** 新增参考样式深灰米色主题 ([2579b21](https://github.com/qsy123-coder/JASM/commit/2579b217881dc73ce73635a92445777e537ddb93))
* **ingame-menu:** 新增参考素材主题 ([a7541b3](https://github.com/qsy123-coder/JASM/commit/a7541b3519ff9812a662e4ee1c22eb22e6bc115f))
* **ingame-menu:** 新增开关同步消息 ([2072f7c](https://github.com/qsy123-coder/JASM/commit/2072f7c299cb3bf716507dacbf5c1fb98b9832fc))
* **ingame-menu:** 新增游戏内菜单行模型 ([049dd9f](https://github.com/qsy123-coder/JASM/commit/049dd9fe451306f78c378263dc16f79a2e3061c2))
* **ingame-menu:** 新增滑块行类型 ([9225808](https://github.com/qsy123-coder/JASM/commit/9225808ad251ffc73742b9bd1877d7c19ce16204))
* **ingame-menu:** 新增菜单标签本地化规则 ([c869c22](https://github.com/qsy123-coder/JASM/commit/c869c2239ae2877ccea37ee12b646c99c1d8a714))
* **ingame-menu:** 新增菜单生成服务 ([3bbd238](https://github.com/qsy123-coder/JASM/commit/3bbd23871caa51e6be02e500ee514a9ad6204525))
* **ingame-menu:** 新增菜单设置模型 ([a20ad1d](https://github.com/qsy123-coder/JASM/commit/a20ad1d0fc19cd221034da519eab48fe6dac9346))
* **ingame-menu:** 新增行条/页签/竖栏/下划线纹理 ([882fccd](https://github.com/qsy123-coder/JASM/commit/882fccd54b0ddb7fa88579d4a0756189a668ba93))
* **ingame-menu:** 无 namespace 的 Mod 自动补 ASCII 命名空间 ([63ac055](https://github.com/qsy123-coder/JASM/commit/63ac0553d989ce2a330cf9bd21cad0ab840d9b0b))
* **ingame-menu:** 无 object_detected 的油光 Mod 也补菜单 ([e261c63](https://github.com/qsy123-coder/JASM/commit/e261c63fec603a49b4e5776a52c51ce110dfb4b9))
* **ingame-menu:** 检测作者已有的可点击菜单 ([a488914](https://github.com/qsy123-coder/JASM/commit/a48891454069ec6677150f1bae0e250f4a927dac))
* **ingame-menu:** 注册菜单服务 ([58506b4](https://github.com/qsy123-coder/JASM/commit/58506b41935af7c3429b9d2bb2cf9e138dde440e))
* **ingame-menu:** 渲染并拖动油光强度滑块 ([17d2e72](https://github.com/qsy123-coder/JASM/commit/17d2e721ff0b34bcd041cf5992e31b6648642aa7))
* **ingame-menu:** 生成与移除菜单产物 ([8072b18](https://github.com/qsy123-coder/JASM/commit/8072b18e75bc1db47e28bca3b521e8c053438364))
* **ingame-menu:** 生成前加载内置字体 ([471eec5](https://github.com/qsy123-coder/JASM/commit/471eec5636d7b4935fe783208b380b719cbea0cd))
* **ingame-menu:** 生成时拷贝参考 PNG 素材 ([ea7df17](https://github.com/qsy123-coder/JASM/commit/ea7df1786cf0a1b1f0a0377b9524f6fa420aef1d))
* **ingame-menu:** 生成游戏内菜单 ini ([9af2c67](https://github.com/qsy123-coder/JASM/commit/9af2c671caa089b1c555a800136393b1986d7e87))
* **ingame-menu:** 用角色 hash 替代全局 object_detected ([40b48e6](https://github.com/qsy123-coder/JASM/commit/40b48e6d881509766949ee3bb815e1bc92d24b21))
* **ingame-menu:** 画廊启用 Mod 后自动生成菜单 ([9bae30b](https://github.com/qsy123-coder/JASM/commit/9bae30b7ad70c80b1475812447b996bc7164bada))
* **ingame-menu:** 程序化菜单面板与悬停纹理 ([093d15a](https://github.com/qsy123-coder/JASM/commit/093d15a294841b12af2efb0125c228c9dddbf209))
* **ingame-menu:** 竖栏重置按钮恢复默认值 ([0592bd9](https://github.com/qsy123-coder/JASM/commit/0592bd9537b226dbbfa0ba871f4ad0bbc3c0f018))
* **ingame-menu:** 纹理配色按主题生成 ([987a6fe](https://github.com/qsy123-coder/JASM/commit/987a6fea59274103c1c095deaa63092412561883))
* **ingame-menu:** 网格启用 Mod 后自动生成菜单 ([c04d41a](https://github.com/qsy123-coder/JASM/commit/c04d41a86f3846101f4e03121caba60ba7394ce5))
* **ingame-menu:** 行保留原始标签 ([39754f3](https://github.com/qsy123-coder/JASM/commit/39754f3c998c2246f5203ffc9c3d5f1291fc0a87))
* **ingame-menu:** 行名称接入中英词表 ([8f893ba](https://github.com/qsy123-coder/JASM/commit/8f893bac638565cf1b484464fd8a3401935ed765))
* **ingame-menu:** 行增加稳定 Key ([c3f6474](https://github.com/qsy123-coder/JASM/commit/c3f6474773b576a93eb9be400b096552891e963c))
* **ingame-menu:** 补充 Handcurf/Inner/Vail 翻译 ([33e8860](https://github.com/qsy123-coder/JASM/commit/33e886069a01ebf250832ad88f0a54c501410b8f))
* **ingame-menu:** 补入尤诺 mod 标签翻译 ([7f01596](https://github.com/qsy123-coder/JASM/commit/7f015961b2a819309f083a91ce1e27ba7f704dcc))
* **ingame-menu:** 补入心月狐 mod 标签翻译 ([8c1a18c](https://github.com/qsy123-coder/JASM/commit/8c1a18cb41a57697a99e62d91a5ba4e5e9e93726))
* **ingame-menu:** 补入椿 mod 标签翻译 ([9844450](https://github.com/qsy123-coder/JASM/commit/98444503e4ae8bb5c761f852f7766618b699e831))
* **ingame-menu:** 补齐 Pluses/Lets 翻译 ([f1a5b0c](https://github.com/qsy123-coder/JASM/commit/f1a5b0c0e6061b1b4db8bc948820587ec3ff2b64))
* **ingame-menu:** 补齐千咲/爱弥斯/琳奈等标签翻译 ([fa14dbf](https://github.com/qsy123-coder/JASM/commit/fa14dbfd0a1d065e5052bd618bc73f03f6626227))
* **ingame-menu:** 解析 global 变量默认值 ([4a189df](https://github.com/qsy123-coder/JASM/commit/4a189df21089205700eb3bcd12914bf15b5990f1))
* **ingame-menu:** 解析 Mod ini 的按键循环行 ([677a673](https://github.com/qsy123-coder/JASM/commit/677a673b14e2ba6ede4939991c537be1876be5f1))
* **ingame-menu:** 解析跳过 DISABLED_ 文件 ([fc85a19](https://github.com/qsy123-coder/JASM/commit/fc85a1934206e3453327276666ce0892eea986f5))
* **ingame-menu:** 计算忽略 JASM namespace 的 ini 内容哈希 ([0bccefa](https://github.com/qsy123-coder/JASM/commit/0bccefa9cf115fe4eb889b0f15d45cb90d0fca48))
* **ingame-menu:** 记录循环变量默认值 ([7a7afc2](https://github.com/qsy123-coder/JASM/commit/7a7afc28368a69bafb43ba09a0abbdb3d8295388))
* **ingame-menu:** 设置增加参考素材目录 ([37c866c](https://github.com/qsy123-coder/JASM/commit/37c866cb80c011d28589014f61b4100dc31fc748))
* **ingame-menu:** 设置增加行布局与主题 ([892da87](https://github.com/qsy123-coder/JASM/commit/892da876e3f8f638a30bc009962654049b6f7f35))
* **ingame-menu:** 设置页主题选择 ([ac659a5](https://github.com/qsy123-coder/JASM/commit/ac659a5b696064843549d61b8e1172937bde70fb))
* **ingame-menu:** 设置页呼出键改为录制输入 ([1927cad](https://github.com/qsy123-coder/JASM/commit/1927cad17f95e99dfc2f0d75ac60d30b753972b5))
* **ingame-menu:** 设置页增加主题下拉 ([5ee4b3d](https://github.com/qsy123-coder/JASM/commit/5ee4b3d55b5571f1bfa521e656947aae189c3e89))
* **ingame-menu:** 设置页增加参考素材目录选择 ([32b3e6c](https://github.com/qsy123-coder/JASM/commit/32b3e6cd927346b8ef1ca093ccb4f563175241a1))
* **ingame-menu:** 设置页支持改键与批量补齐 ([6113bf6](https://github.com/qsy123-coder/JASM/commit/6113bf6d62d9367e7a58b2fb6d794678c753b7e2))
* **ingame-menu:** 设置页新增菜单区块 ([4f65021](https://github.com/qsy123-coder/JASM/commit/4f65021baf38496b56a71a0196706f49a9a0e6d7))
* **ingame-menu:** 设置页选择参考素材目录 ([6b1b304](https://github.com/qsy123-coder/JASM/commit/6b1b3047d0096f6e9ebf16e995861e429badae26))
* **ingame-menu:** 详情页增加自定义行按钮 ([1041da2](https://github.com/qsy123-coder/JASM/commit/1041da24c4eb10a56eeeb55fa0be107bba071793))
* **ingame-menu:** 详情页支持生成与移除菜单 ([d54ff67](https://github.com/qsy123-coder/JASM/commit/d54ff678180f68b6920aa886c7ecb8f53c8c8071))
* **ingame-menu:** 详情页新增菜单入口 ([497fce8](https://github.com/qsy123-coder/JASM/commit/497fce87e0464530e1b9b1bcf9a3553e842247c0))
* **ingame-menu:** 详情页自定义菜单行 ([c84666a](https://github.com/qsy123-coder/JASM/commit/c84666af0163ad2f448d461235b53129b34825fc))
* **ingame-menu:** 资源支持引用 PNG 素材 ([7a8b3bc](https://github.com/qsy123-coder/JASM/commit/7a8b3bc9dd2b4f1551f3deddad6780cafa49e8f6))
* **ingame-menu:** 键盘导航/选中高亮/主题接入 ([861f7bf](https://github.com/qsy123-coder/JASM/commit/861f7bfca2eb0bf6bfed6230781892411c7f94e6))
* **ingame-menu:** 门控改用 present 标志并支持注入行 ([6f59b21](https://github.com/qsy123-coder/JASM/commit/6f59b213d9573a5fbe05589a3ff03bcdd5c06760))
* **ingame-menu:** 页签按选中态使用不同描边 ([48990d8](https://github.com/qsy123-coder/JASM/commit/48990d8b7572196feaba8b06f03b9180ec12a302))
* **ingame-menu:** 默认主题改为参考样式 ([c9dde0e](https://github.com/qsy123-coder/JASM/commit/c9dde0e4a0cc1fab139e4ba2811f312c1eb83ac2))
* **menu:** 新增 AllowWithExistingClickableMenu 选项 ([8175291](https://github.com/qsy123-coder/JASM/commit/8175291333c5567d6d4246972b95650780a19d50))
* **menu:** 滑块按上限归一化并渲染值文本，版本升到 35 ([a9a2f5f](https://github.com/qsy123-coder/JASM/commit/a9a2f5feac20455ac1028059a360f7ade3e65209))
* **menu:** 行模型支持滑块上限与循环值显示文本 ([8d1f235](https://github.com/qsy123-coder/JASM/commit/8d1f235988126008803b911a65f00aefb25fe60b))
* **oil-gloss:** 允许手动分组绕过发型 Mod 跳过 ([3fca202](https://github.com/qsy123-coder/JASM/commit/3fca2026647869c9810adf6c8cbfc9ab777ff9be))
* **oil-gloss:** 内置 KatFXMatcap 本体资源 ([e53cf67](https://github.com/qsy123-coder/JASM/commit/e53cf67d96b524c800268e0b89e01587c0b06ed0))
* **oil-gloss:** 加油光后自动生成菜单（含无 Key 段 Mod） ([e3b4dcc](https://github.com/qsy123-coder/JASM/commit/e3b4dcc8604bb2e0a200eb48e1346de530074771))
* **oil-gloss:** 启动时复位全局油光变量 ([f678bc4](https://github.com/qsy123-coder/JASM/commit/f678bc49114b9d0efadb9fa233bf304d4782ad24))
* **oil-gloss:** 启动时调用油光变量复位 ([44b7c5e](https://github.com/qsy123-coder/JASM/commit/44b7c5e99b7ca34f8a53f84ce44bc6b27796625d))
* **oil-gloss:** 头部区一律不包油光 ([523f4d5](https://github.com/qsy123-coder/JASM/commit/523f4d52e6e21d77a1cf4cbc20da080cf5ac85dc))
* **oil-gloss:** 强度上限与贴图变量常量，本体版本升到 3 ([3fc9d27](https://github.com/qsy123-coder/JASM/commit/3fc9d2768fff12affed14cd6aa03ea2de16e4405))
* **oil-gloss:** 强度读写上限改为 2.0 ([becced8](https://github.com/qsy123-coder/JASM/commit/becced8de0abb9592f9bc5de48a45bfe09e28b15))
* **oil-gloss:** 打开详情页时自动升级本体与旧补丁 ([e088e29](https://github.com/qsy123-coder/JASM/commit/e088e29216e8508e97143e4e4bcd95e0a108e24e))
* **oil-gloss:** 打补丁时记录已选网格分组 ([fdb00c6](https://github.com/qsy123-coder/JASM/commit/fdb00c6b066960e119e71e31af7ae5a782f689ad))
* **oil-gloss:** 扫描结果标记贴花等叠加网格 ([7a68cdd](https://github.com/qsy123-coder/JASM/commit/7a68cddb9d48d3cce2905a144c61d9a84c96f83c))
* **oil-gloss:** 扫描结果记录网格高度范围 ([a53583a](https://github.com/qsy123-coder/JASM/commit/a53583ab796e692744ece92351b3283f7eca2fa2))
* **oil-gloss:** 按索引区间排除头部与纯发型 Mod ([e58b118](https://github.com/qsy123-coder/JASM/commit/e58b118bf5e77108c019b3f6fdf7d25be886b7cf))
* **oil-gloss:** 按网格高度选身体并排除头部 ([d5f8593](https://github.com/qsy123-coder/JASM/commit/d5f85934893d4366d56af76dbbb94c99fea19859))
* **oil-gloss:** 支持全局强度与排除最大网格重打 ([a5985b0](https://github.com/qsy123-coder/JASM/commit/a5985b0b5db711af761b9dc06bf5274cb7c996c4))
* **oil-gloss:** 支持按自定义分组重打 ([0f4337b](https://github.com/qsy123-coder/JASM/commit/0f4337b2f031aad040c0711f1be27f7651e5bdee))
* **oil-gloss:** 支持逐块试亮与按记录恢复分组 ([705709a](https://github.com/qsy123-coder/JASM/commit/705709a89940014e10e96aa60c0a2cdcbe3e0698))
* **oil-gloss:** 新增 drawcall 扫描与自动分组 ([94a5a63](https://github.com/qsy123-coder/JASM/commit/94a5a63e7c8e8dc33b1a07280f3083a5a47c9a90))
* **oil-gloss:** 新增 F7 菜单油光三行 ([b1a5a1e](https://github.com/qsy123-coder/JASM/commit/b1a5a1e90e651806a868eea8b1f6e9bcf405c6c1))
* **oil-gloss:** 新增 ini 补丁、备份与撤销 ([f322dcd](https://github.com/qsy123-coder/JASM/commit/f322dcdb33df400f15a375466288d20a79d9ef1f))
* **oil-gloss:** 新增全局油光强度设置 ([8a71f7b](https://github.com/qsy123-coder/JASM/commit/8a71f7b7a8ebb208529f120764434f214007a118))
* **oil-gloss:** 新增开关表达式求值器 ([89bd2fc](https://github.com/qsy123-coder/JASM/commit/89bd2fca2d9ba2fd4c1f4d638280a3ceaafe01f7))
* **oil-gloss:** 新增本体复制与接管 ([d1c7a91](https://github.com/qsy123-coder/JASM/commit/d1c7a9197d67cffb45b1afc9b641bbec0f1d1d52))
* **oil-gloss:** 新增油光协议与状态模型 ([1202e3d](https://github.com/qsy123-coder/JASM/commit/1202e3d520bc7416985dd8454962786a64ad6f72))
* **oil-gloss:** 新增油光应用层服务 ([9ff148a](https://github.com/qsy123-coder/JASM/commit/9ff148ab67891db70a26aa7b16105a749e621a66))
* **oil-gloss:** 新补丁写入版本并公开清单写回 ([ee91f81](https://github.com/qsy123-coder/JASM/commit/ee91f817fd56b5ab0e45a87ff71f7387c032c415))
* **oil-gloss:** 旧版本体升级与清单补全 ([c950daf](https://github.com/qsy123-coder/JASM/commit/c950dafa42abedd6617fd5b5f856d622efe35db5))
* **oil-gloss:** 本体版本升到 4，物理键不再关闭油光 ([8524565](https://github.com/qsy123-coder/JASM/commit/8524565245015ced42f2cc2769c1713f93edc05a))
* **oil-gloss:** 注册油光服务 ([e28c15f](https://github.com/qsy123-coder/JASM/commit/e28c15f5c3c6af7e875b73032eab804393a1e98d))
* **oil-gloss:** 清单记录本体与补丁版本 ([bdf190f](https://github.com/qsy123-coder/JASM/commit/bdf190fdb20ae3c04b8d0b217bd55aefc60fe7b6))
* **oil-gloss:** 物理键强度上限提高到 2.0 ([0ab1f86](https://github.com/qsy123-coder/JASM/commit/0ab1f867d457d69a44725a9e27150a4172aab750))
* **oil-gloss:** 状态清单记录网格分组 ([c165b20](https://github.com/qsy123-coder/JASM/commit/c165b20ee0e7645c808f94af4e61b4d1ff2f97cc))
* **oil-gloss:** 精简详情页油光入口 ([beda6a4](https://github.com/qsy123-coder/JASM/commit/beda6a4a5d64c19634ac1f7e0ca8f3e0904f2c16))
* **oil-gloss:** 自动分组优先选默认可见网格 ([d524b69](https://github.com/qsy123-coder/JASM/commit/d524b693a02e0617d1c50fce489fe76ce39ac654))
* **oil-gloss:** 菜单新增油光贴图行并提高滑块上限 ([1da4303](https://github.com/qsy123-coder/JASM/commit/1da4303bad12c0c4749c3ff5607a99c4763a6ff3))
* **oil-gloss:** 菜单注入油光强度滑块行 ([45f9795](https://github.com/qsy123-coder/JASM/commit/45f979512939cbaf29e019f618083b126b4611e1))
* **oil-gloss:** 衣物油光默认关闭并新增强度变量 ([f7b0908](https://github.com/qsy123-coder/JASM/commit/f7b0908821fec299b2aa1d365b2f40596e8f245b))
* **oil-gloss:** 衣物组覆盖全部非身体可见网格 ([57ec570](https://github.com/qsy123-coder/JASM/commit/57ec57069cf85948f19bebcb98bb428af898ce59))
* **oil-gloss:** 补丁版本升到 3 以重打旧补丁 ([ae94593](https://github.com/qsy123-coder/JASM/commit/ae945933a9f665cac2366337b5ddfb2a6373212c))
* **oil-gloss:** 记录 drawcall 默认可见性 ([28f51f1](https://github.com/qsy123-coder/JASM/commit/28f51f1f19546238514cf78ffe6b8200834fab51))
* **oil-gloss:** 识别 BodyVersion 2 旧本体 ([d1d2e59](https://github.com/qsy123-coder/JASM/commit/d1d2e595a2eaea136d53e98c928ac57ce6e68198))
* **oil-gloss:** 识别 BodyVersion 3 旧本体 ([af63bf1](https://github.com/qsy123-coder/JASM/commit/af63bf1a5e5d448314c3873e2cb6ecd4d809ee4f))
* **oil-gloss:** 详情页强度滑块与自动刷新 ([e8ddc73](https://github.com/qsy123-coder/JASM/commit/e8ddc73bc001a16e5bbcbfb4b8c999ea57c01f0f))
* **oil-gloss:** 详情页手动调整油光分组 ([efdae7f](https://github.com/qsy123-coder/JASM/commit/efdae7f20b2794bb3ae1cad03ba45f0a88234c4c))
* **oil-gloss:** 详情页改为单个开关与逐块识别身体 ([b251a71](https://github.com/qsy123-coder/JASM/commit/b251a7198598f61c3540dedffd79bfde3aacc803))
* **oil-gloss:** 详情页油光入口与状态 ([6816843](https://github.com/qsy123-coder/JASM/commit/68168430cd776ee7878516a329eeb5ea9ca98397))
* **oil-gloss:** 详情页油光区块 ([c455a71](https://github.com/qsy123-coder/JASM/commit/c455a7174dcbfb0c0f1f3a3af1308c039237f0cf))
* **oil-gloss:** 详情页油光强度滑块与重打按钮 ([d752a21](https://github.com/qsy123-coder/JASM/commit/d752a213165636189cb480414fe4da7ee83f263d))
* **oil-gloss:** 读取网格高度识别身体与头部 ([c30aa64](https://github.com/qsy123-coder/JASM/commit/c30aa64318e5625ee96bbfe087d1e2ad8e7ac98a))
* **oil-gloss:** 调整分组按钮 ([65930b1](https://github.com/qsy123-coder/JASM/commit/65930b14cd43efeb9476effba9b52178a4e31127))
* **oil-gloss:** 逐块识别显示贴花标签 ([9e01e0f](https://github.com/qsy123-coder/JASM/commit/9e01e0f90f36c82b259ce33ba6c25780a938463e))
* **oil-gloss:** 逐块识别显示部位名 ([6bd7ec2](https://github.com/qsy123-coder/JASM/commit/6bd7ec29e732b11dc187989e6891d0e16d91f7b9))
* **overlay:** 每行添加或撤销油光 ([444f69b](https://github.com/qsy123-coder/JASM/commit/444f69b9ca3b426b8f0b0d3be197f9a800cbda74))
* **overlay:** 每行生成/打开菜单命令 ([d06aa27](https://github.com/qsy123-coder/JASM/commit/d06aa2738175e145108506f228801ccd162fbb2c))
* **overlay:** 油光操作后自动 F10 ([7478eee](https://github.com/qsy123-coder/JASM/commit/7478eeef3b74c5fdcac986e42bb4df1502d24b9b))
* **overlay:** 浮窗显示时转发游戏内菜单键 ([140d622](https://github.com/qsy123-coder/JASM/commit/140d6220bed77fcb0a72f769a912fe01562efbcf))
* **overlay:** 菜单键转发与初始化自愈 ([b07e37d](https://github.com/qsy123-coder/JASM/commit/b07e37ddab614be39af6c801ad42f602364d942c))
* **overlay:** 行内油光按钮状态与命令 ([cced83d](https://github.com/qsy123-coder/JASM/commit/cced83d1bea55af44e615e106fc347dfba9ad7d4))
* **overlay:** 行内菜单按钮、自动生成开关与隐藏 UHD 修复 ([da3269d](https://github.com/qsy123-coder/JASM/commit/da3269d6a271b099f2f27c30ab4bac1768a38c8a))
* **overlay:** 行内菜单按钮、菜单键提示与外部变更同步 ([3c5fc20](https://github.com/qsy123-coder/JASM/commit/3c5fc20fd0f3965a4a5fe6699565d26a1ec4789d))
* **overlay:** 行尾油光按钮 ([11ce779](https://github.com/qsy123-coder/JASM/commit/11ce779333ca4ba3142b31080afdcdb5169c251b))
* **uhd-mapper:** active-mod.json 模型 ([c5a112a](https://github.com/qsy123-coder/JASM/commit/c5a112a8d1326498cba87a0826c1da59c03333ca))
* **uhd-mapper:** apply 模式按 UHD hash 替换 SRV ([eae03da](https://github.com/qsy123-coder/JASM/commit/eae03da5f954a55755177a37edb20f826fb6c1f7))
* **uhd-mapper:** D3D11 创建/绑定钩子（M1 仪器） ([c0de3bf](https://github.com/qsy123-coder/JASM/commit/c0de3bf299aa41f3473aee0bb127be13b7f680e8))
* **uhd-mapper:** D3D11 钩子接口 ([3ab286f](https://github.com/qsy123-coder/JASM/commit/3ab286f99d509f2718f7b1a134a4abf738bb3888))
* **uhd-mapper:** DDS 纹理缓存接口 ([9a05d89](https://github.com/qsy123-coder/JASM/commit/9a05d891ceeb7333ad4d560e4632cc946344e054))
* **uhd-mapper:** DDS 缓存按视图格式区分 ([7727b64](https://github.com/qsy123-coder/JASM/commit/7727b64a34a756472b66452b526930d52ca857f5))
* **uhd-mapper:** DllMain 改为拉起 MapperApp ([04744f2](https://github.com/qsy123-coder/JASM/commit/04744f25667f13706c1ec2b82edf13559f20e11d))
* **uhd-mapper:** learn 模式定期落盘观察结果 ([14ebf6b](https://github.com/qsy123-coder/JASM/commit/14ebf6b6f105c42a05d082ea3b19b2f22706e651))
* **uhd-mapper:** mapper.ini 配置模型 ([3b42b45](https://github.com/qsy123-coder/JASM/commit/3b42b454e12d3294d4ccb8473aee9c0151973d96))
* **uhd-mapper:** UHD 别名表接口 ([66a8585](https://github.com/qsy123-coder/JASM/commit/66a8585a92a254a026aa2293cb070e201b9c2c0c))
* **uhd-mapper:** 保存并查询 SRV 视图描述 ([a51609b](https://github.com/qsy123-coder/JASM/commit/a51609b70a670eac79107a11cb9818e38648b2a4))
* **uhd-mapper:** 最小 JSON DOM ([0f2f276](https://github.com/qsy123-coder/JASM/commit/0f2f276aebdc78d8338582dceb4eaf93d85bfad3))
* **uhd-mapper:** 别名表构建与冲突判定 ([8f57218](https://github.com/qsy123-coder/JASM/commit/8f572183d87bb6936778f53307508a93958fa0f8))
* **uhd-mapper:** 加载 DDS 并创建纹理/SRV ([4d2d129](https://github.com/qsy123-coder/JASM/commit/4d2d129b431141fbcd0bd049346ced7da4e912c4))
* **uhd-mapper:** 叠加 desc hash 与屏幕分辨率替换 ([cbf7570](https://github.com/qsy123-coder/JASM/commit/cbf7570e5d485e910631594b011886ac8ac337c5))
* **uhd-mapper:** 实现 3DMigoto 的最终纹理 hash ([a758a49](https://github.com/qsy123-coder/JASM/commit/a758a4923fdefe1a47d1624ba84c4c179c5a15f7))
* **uhd-mapper:** 实现 CRC32C（SSE4.2 + 软件回退） ([4e0615a](https://github.com/qsy123-coder/JASM/commit/4e0615ab59339dde8f1b8ea14f1700579aff2baa))
* **uhd-mapper:** 实现 draw 身份采样与落盘 ([ad461ed](https://github.com/qsy123-coder/JASM/commit/ad461ed12e1d246b851883229af0273b7f733295))
* **uhd-mapper:** 实现 hash 写入/复制 ([04fb35d](https://github.com/qsy123-coder/JASM/commit/04fb35dae72cde9ed21ba49cb1de52f0734c8462))
* **uhd-mapper:** 实现最小 JSON 解析器 ([d20187e](https://github.com/qsy123-coder/JASM/commit/d20187e440f1d0078d1bdb11c3fcf0c2b87616d9))
* **uhd-mapper:** 实现贴图格式同族判定 ([40e5ef2](https://github.com/qsy123-coder/JASM/commit/40e5ef2080f04234c929dc9eca118934e10e60bd))
* **uhd-mapper:** 工作线程、清单重载与就绪事件 ([5d829d0](https://github.com/qsy123-coder/JASM/commit/5d829d071e5fa92ce5bb913752c7bada8327b43b))
* **uhd-mapper:** 应用 DDS 缓存上限配置 ([35869f7](https://github.com/qsy123-coder/JASM/commit/35869f709a59f0a62616fb3c905ec9fc603d1498))
* **uhd-mapper:** 异步日志与 8MB 轮转 ([5a50fa6](https://github.com/qsy123-coder/JASM/commit/5a50fa6fb300b9131092527928354694b54380c7))
* **uhd-mapper:** 异步日志接口 ([3814a6e](https://github.com/qsy123-coder/JASM/commit/3814a6ed581e5d8c10f134f8476018ceea90a947))
* **uhd-mapper:** 挂钩索引缓冲与 draw 身份 ([2b58503](https://github.com/qsy123-coder/JASM/commit/2b58503da3c6fc2c91938e59802b302317c40a82))
* **uhd-mapper:** 按 3DMigoto 规则组合与传播 hash ([cf5781e](https://github.com/qsy123-coder/JASM/commit/cf5781e6b353aa348da49739f4fbb794388f40ef))
* **uhd-mapper:** 按 DXGI 格式计算 mip0 贴图 hash ([4fa3fc0](https://github.com/qsy123-coder/JASM/commit/4fa3fc0956f1840302c51d6337ae928a4cc8fcb1))
* **uhd-mapper:** 捕获屏幕分辨率并传递 data hash ([8afcc55](https://github.com/qsy123-coder/JASM/commit/8afcc553a83000c23df82177b55f291b932fc22a))
* **uhd-mapper:** 摘要输出更新路径 hash 数 ([040b575](https://github.com/qsy123-coder/JASM/commit/040b5752521090aaeed7f93749d3e7c8aed5ceda))
* **uhd-mapper:** 摘要输出歧义绑定数 ([742f8a5](https://github.com/qsy123-coder/JASM/commit/742f8a5fad8a330c80f1dafad75687f73634401c))
* **uhd-mapper:** 新增 CRC32C 接口 ([1784927](https://github.com/qsy123-coder/JASM/commit/17849279968110789311a60f5c54b432bcc2b079))
* **uhd-mapper:** 新增 learn 配置项 ([e34cff6](https://github.com/qsy123-coder/JASM/commit/e34cff65ba256305c0065d62bc182d70a44e3126))
* **uhd-mapper:** 新增贴图格式同族判定接口 ([37d1e84](https://github.com/qsy123-coder/JASM/commit/37d1e84bc69f8a5dc5258fefdcb199904f8a4a25))
* **uhd-mapper:** 映射主流程接口 ([5e14842](https://github.com/qsy123-coder/JASM/commit/5e1484242349bf99f13e398c769523fc994c9661))
* **uhd-mapper:** 暴露别名歧义查询 ([106a0f1](https://github.com/qsy123-coder/JASM/commit/106a0f1b202c14ad7d53f018b5e8f71b153e915e))
* **uhd-mapper:** 更新路径写入实时纹理描述 ([8bebc9b](https://github.com/qsy123-coder/JASM/commit/8bebc9b0df58c9d458bb9c02ba2da9d744ad5159))
* **uhd-mapper:** 替换时传递视图格式并记录歧义 ([7c4e17a](https://github.com/qsy123-coder/JASM/commit/7c4e17a015d3d9a716ada85caca55afde171f079))
* **uhd-mapper:** 每 10 秒写 observed-textures.tsv ([eeef044](https://github.com/qsy123-coder/JASM/commit/eeef04474b37d41f68c1c4f0efd7cc960e1c81c4))
* **uhd-mapper:** 注册表保存原始描述与 data hash ([7186614](https://github.com/qsy123-coder/JASM/commit/718661447af7cb9c0f3644faab8b5043c9e86cec))
* **uhd-mapper:** 注册表支持更新路径补写 hash 与 desc 查询 ([d49bd63](https://github.com/qsy123-coder/JASM/commit/d49bd638c95605eb9e0e51ec6fc2fc9c659391e9))
* **uhd-mapper:** 纹理/SRV 哈希登记 ([bae7f9c](https://github.com/qsy123-coder/JASM/commit/bae7f9c85549e9d7a4bb50b14c37ad158044a00e))
* **uhd-mapper:** 纹理/SRV 注册表接口 ([2e1da2b](https://github.com/qsy123-coder/JASM/commit/2e1da2b4b159c8f0bf6cc3a573d45331c50842e1))
* **uhd-mapper:** 统计歧义绑定 ([cc6f99f](https://github.com/qsy123-coder/JASM/commit/cc6f99f43f2810436d674eb3b52838f2d71fd3d9))
* **uhd-mapper:** 观察学习采样接口 ([4f0f092](https://github.com/qsy123-coder/JASM/commit/4f0f0920c7a8655b6aeac79240dfb8b0b15c28b9))
* **uhd-mapper:** 观测清单落盘接口 ([54bcf6a](https://github.com/qsy123-coder/JASM/commit/54bcf6a65fe56ada8b2748f4c957b39186db1885))
* **uhd-mapper:** 观测纹理清单与带描述的 hash 写入 ([d9523bb](https://github.com/qsy123-coder/JASM/commit/d9523bb331139a8998ad595458f730e85434606e))
* **uhd-mapper:** 解析 active-mod.json v1 ([1905412](https://github.com/qsy123-coder/JASM/commit/19054121ae0cd85a8404f0b5595b7bb0d9f8a3fe))
* **uhd-mapper:** 解析 learn=1 ([1d5a9aa](https://github.com/qsy123-coder/JASM/commit/1d5a9aad1cc0a9f837472bf85b0ac85d8edfd109))
* **uhd-mapper:** 计数器补充 updatedHashes ([a447353](https://github.com/qsy123-coder/JASM/commit/a4473532184d1cd7a8efdfc556251a65f3076e32))
* **uhd-mapper:** 记录 SRV 视图格式与维度 ([ebdb441](https://github.com/qsy123-coder/JASM/commit/ebdb441c3357478e4ae29d542b3652b7d366e10f))
* **uhd-mapper:** 记录去重后的纹理 hash/格式/尺寸 ([28fbe42](https://github.com/qsy123-coder/JASM/commit/28fbe42b312cb5c92f17c6c0a1f5c734e0fd69c3))
* **uhd-mapper:** 读取 mapper.ini 与 disable.flag ([12db2db](https://github.com/qsy123-coder/JASM/commit/12db2db5d161674b3f479ca0affe6c5afd2b7b48))
* **uhd-mapper:** 贴图 hash 计算接口 ([ad2dbe5](https://github.com/qsy123-coder/JASM/commit/ad2dbe54ceaf01736b7f2c4094e52cfe0798df5d))
* **uhd-mapper:** 路径包含与 .dds 校验 ([d802c1e](https://github.com/qsy123-coder/JASM/commit/d802c1eefca5b3cc405bb7130e4cdb99b3787dc8))
* **uhd-mapper:** 路径安全接口 ([ae6a01c](https://github.com/qsy123-coder/JASM/commit/ae6a01cf30c27970532ac00f2b1c84aea375e323))
* **uhd-mapper:** 钩住 Map/Unmap/UpdateSubresource/Copy 计算贴图 hash ([6c8770b](https://github.com/qsy123-coder/JASM/commit/6c8770b1eda43ca6e20e6b515c0637871f6674cc))
* **uhd:** 一键学习前先执行基础哈希修复 ([97361e3](https://github.com/qsy123-coder/JASM/commit/97361e394e7e69990d7f22b8c5813ef65e37898a))
* **uhd:** 修复页增加内置映射导入按钮 ([40cec9c](https://github.com/qsy123-coder/JASM/commit/40cec9ce3a9ae02cc84c604f9c42c846e6709609))
* **uhd:** 修复页增加按档位启动按钮与说明 ([7d3b257](https://github.com/qsy123-coder/JASM/commit/7d3b257146eb051c387dd46c761ef6dbd3b3920e))
* **uhd:** 修复页增加覆盖体检入口 ([31eb7f8](https://github.com/qsy123-coder/JASM/commit/31eb7f8c07904dfa62564a1cc5e6b33c837a226b))
* **uhd:** 修复页重排并加入一键学习入口 ([88ec3bf](https://github.com/qsy123-coder/JASM/commit/88ec3bf411baec8e7d0a3907c69c15e2569ed318))
* **uhd:** 启动前自动导入 Rocket 内置映射 ([60d67be](https://github.com/qsy123-coder/JASM/commit/60d67be3cc7e6ab37329cfb9f858be3b3fc3a470))
* **uhd:** 新增 Mod 库 UHD 覆盖体检 ([865c16c](https://github.com/qsy123-coder/JASM/commit/865c16ce43e4c5ccca54421ddad736b399cb3ca5))
* **uhd:** 新增学习模式配置与观察文件工具 ([0ae4ed5](https://github.com/qsy123-coder/JASM/commit/0ae4ed5b3c6ad684ee3a7619eb0458f99685f75a))
* **uhd:** 段生成使用合并后的学习数据 ([6fec47d](https://github.com/qsy123-coder/JASM/commit/6fec47d7d7512f5843a46219190ea707cd45613e))
* **uhd:** 注入启动前自动补齐 UHD 覆盖段 ([54cfc03](https://github.com/qsy123-coder/JASM/commit/54cfc03016229420e25dfda92afacfa4fa1e79f0))
* **uhd:** 浮窗一键两次观察自学习向导 ([6938550](https://github.com/qsy123-coder/JASM/commit/69385502fa3a47c97558d5d95c208959561f8dd6))
* **uhd:** 浮窗一键体检 Mod 覆盖 ([a30525b](https://github.com/qsy123-coder/JASM/commit/a30525ba82dda5519cf32490e13a4bb56cf2bb18))
* **uhd:** 浮窗传递注入服务 ([7b1e56f](https://github.com/qsy123-coder/JASM/commit/7b1e56f9f7f1aaec7962fb7e0a412f246130c9b5))
* **uhd:** 浮窗导入 Rocket 内置映射 ([cc97c9a](https://github.com/qsy123-coder/JASM/commit/cc97c9ae73af87b7eeacfd7bbceefda2063b4170))
* **uhd:** 浮窗按所选档位启动游戏 ([2be773f](https://github.com/qsy123-coder/JASM/commit/2be773f93cad59408471a554439964b7c0bdeb87))
* **uhd:** 浮窗注入启动服务用于自学习 ([85ca2bf](https://github.com/qsy123-coder/JASM/commit/85ca2bf722a298b404abfbc65831ab4d6bc44ab8))
* **uhd:** 清单生成合并 JASM 自学习数据 ([7954248](https://github.com/qsy123-coder/JASM/commit/795424850f0979961ae4a65b37c57c9df56dc9fe))
* **uhd:** 生成器报告命中的 HD hash ([4a7e18d](https://github.com/qsy123-coder/JASM/commit/4a7e18d4acdc451c2f5987dca618dcaeb7c255dd))
* **uhd:** 解析 Rocket DLL 内嵌的官方映射表 ([f7fa74c](https://github.com/qsy123-coder/JASM/commit/f7fa74c10eea77923ba18d36d219a6696c423e4e))
* **uhd:** 解析当前角色已启用 mod 供启动前补齐 ([0ef7872](https://github.com/qsy123-coder/JASM/commit/0ef7872553b423fbd94998d1daa198f73bac3df5))
* **uhd:** 记录 Rocket DLL 路径设置 ([36f292a](https://github.com/qsy123-coder/JASM/commit/36f292aa5d8bb3c23c06fad05afe0d31b094052e))
* **uhd:** 配对观察结果并保存学习库 ([a5e4b55](https://github.com/qsy123-coder/JASM/commit/a5e4b55b1683146029a9e190311e6d6013f93aad))


### Bug Fixes

* **elevator:** GetModuleHandleW 缺少 Unicode 编组导致启动注入必然失败 ([3e84943](https://github.com/qsy123-coder/JASM/commit/3e849434d1d0fa8e518259d1ab857af4c1698720))
* **ingame-menu:** Mod 面板提示改为 F6 ([d4f8604](https://github.com/qsy123-coder/JASM/commit/d4f86041c04f516dabd89fb429b082d2385374a1))
* **ingame-menu:** Mod 面板提示改为 F7 ([df8a250](https://github.com/qsy123-coder/JASM/commit/df8a250d6c151239572be9b21eabf6ccee3d6156))
* **ingame-menu:** 修复设置页路径选择器空引用 ([0e5d9d0](https://github.com/qsy123-coder/JASM/commit/0e5d9d0fca2c9adfce2eb18a757922f6cfc30448))
* **ingame-menu:** 参考样式标签改用小号常规字重 ([15c5fb7](https://github.com/qsy123-coder/JASM/commit/15c5fb71a708152c54ddcc0bacd213ec077bd40a))
* **ingame-menu:** 启用油光的 Mod 视为有菜单行 ([69ccd2d](https://github.com/qsy123-coder/JASM/commit/69ccd2d23ea473a0e6bdb412555cc1620eb5034b))
* **ingame-menu:** 呼出键按当前角色门控并拉开标题间距 ([060b9e3](https://github.com/qsy123-coder/JASM/commit/060b9e3895df06a732bc345ec6d89892ee214e1b))
* **ingame-menu:** 呼出键改 cycle 脉冲 + Present 检测变化 ([d93bbf2](https://github.com/qsy123-coder/JASM/commit/d93bbf20d466b4ea6a779d3a4935ab8119548a54))
* **ingame-menu:** 呼出键改为 hold + 按下沿翻转 ([b04a913](https://github.com/qsy123-coder/JASM/commit/b04a91366544e1b6783c6e9b139aa68c98909e72))
* **ingame-menu:** 安装钩子跳过常驻 Mod ([34321b8](https://github.com/qsy123-coder/JASM/commit/34321b87d2ef5c36dba80e77c334792c1ba195f2))
* **ingame-menu:** 对话框级捕获按键，兼容菜单键 ([7d10e93](https://github.com/qsy123-coder/JASM/commit/7d10e93d7f67894d87cd44885c384b64c41c77fd))
* **ingame-menu:** 批量补齐自动重建旧版菜单 ([1a13e95](https://github.com/qsy123-coder/JASM/commit/1a13e951a7f31fce30695d31c3856ba6e1bd04a8))
* **ingame-menu:** 批量补齐跳过无 object_detected 的常驻 Mod ([c57ce89](https://github.com/qsy123-coder/JASM/commit/c57ce89a2165aafc5e79a9b98f90467b4431ec87))
* **ingame-menu:** 暴露 object_detected 检测并新增跳过状态 ([ad01630](https://github.com/qsy123-coder/JASM/commit/ad016301eb83483ed10279978b18fb7c7d8738c0))
* **ingame-menu:** 服务层默认呼出键改为 F6 ([aebcf45](https://github.com/qsy123-coder/JASM/commit/aebcf451ee1a366eaf6989687f2bf0396ac77cd7))
* **ingame-menu:** 服务层默认呼出键改为 F7 ([afde1f6](https://github.com/qsy123-coder/JASM/commit/afde1f68b51eb530e848fa6a2e641a1eacc00bb8))
* **ingame-menu:** 移除键盘导航，修复分页被重置 ([3ad807e](https://github.com/qsy123-coder/JASM/commit/3ad807ed33122d18c37d29141d3a324f289831dd))
* **ingame-menu:** 补齐门控 if 缺少的 endif ([70910d1](https://github.com/qsy123-coder/JASM/commit/70910d154404fd9010ed7afef3e16bc8e8d61e4d))
* **ingame-menu:** 设置页文案改为 F6 ([076fbde](https://github.com/qsy123-coder/JASM/commit/076fbde0777130b83b4354b4cdc76e4fc56f8215))
* **ingame-menu:** 设置页文案改为 F7 ([c1d234e](https://github.com/qsy123-coder/JASM/commit/c1d234e887835a5c21f5de974215491c7d802c20))
* **ingame-menu:** 设置页默认呼出键改为 F6 ([81fe902](https://github.com/qsy123-coder/JASM/commit/81fe902fb4b0eeea351422bd004a7e1b57b5febc))
* **ingame-menu:** 设置页默认呼出键改为 F7 ([07707fb](https://github.com/qsy123-coder/JASM/commit/07707fbceb94c99d097a047dadd931e14218ef28))
* **ingame-menu:** 设置默认呼出键改为 F6 ([cfcfb84](https://github.com/qsy123-coder/JASM/commit/cfcfb846daa85cb99d117f90f4b8cd5fc21c38f5))
* **ingame-menu:** 设置默认呼出键改为 F7 ([66b7b4d](https://github.com/qsy123-coder/JASM/commit/66b7b4d876cb6fdaea387b72478a34f4a095ceb2))
* **ingame-menu:** 门控按角色隔离并自检纹理写入 ([ca58864](https://github.com/qsy123-coder/JASM/commit/ca588643bad5d7ccbbe6a1b9a415167b004c22a8))
* **ingame-menu:** 门控改到 Present 自动归零 ([c9c0457](https://github.com/qsy123-coder/JASM/commit/c9c0457b4f715dd7af911ebb7bbd6c01b8f87068))
* **ingame-menu:** 默认主题改为参考素材 ([654a765](https://github.com/qsy123-coder/JASM/commit/654a76518556e29e92c2ddefb6aa1b59933a5e57))
* **ingame-menu:** 默认呼出键 F8 改为 F6 ([a3f03ae](https://github.com/qsy123-coder/JASM/commit/a3f03aee852a967b65b0493f782becbb4fb58cac))
* **ingame-menu:** 默认呼出键改为 F7（F6 被 WWMI 占用） ([5809c40](https://github.com/qsy123-coder/JASM/commit/5809c40d5367101b49376f7ea62a90eefab432ca))
* **ingame-menu:** 鼠标命中改用 cursor_screen_x/y ([d53488a](https://github.com/qsy123-coder/JASM/commit/d53488a9906ad82c02d971d32b804f302a59276b))
* **menu:** 允许油光在作者已有可点击菜单时仍生成 ([2d40faf](https://github.com/qsy123-coder/JASM/commit/2d40fafcea3ec615efd3c454c4ace09af2b020d6))
* **mod-list:** 外部删除/改名时按大小写不敏感路径匹配 ([c9f567d](https://github.com/qsy123-coder/JASM/commit/c9f567d48471ad52ff8be4c3b82149f51d61fe4d))
* **oil-gloss:** * 只切贴图、- 最低 0.2 ([7551c43](https://github.com/qsy123-coder/JASM/commit/7551c43f08b058774a82e10809072ab4d7c77411))
* **oil-gloss:** 修正 if/endif 条件追踪并取消发型名跳过 ([ecda73f](https://github.com/qsy123-coder/JASM/commit/ecda73f614427990d96a13b70454f96944fa6728))
* **oil-gloss:** 允许只包衣物分组 ([a93d952](https://github.com/qsy123-coder/JASM/commit/a93d9524f5ef8bd69d912fe88f38fac26e04d70d))
* **oil-gloss:** 先校验选择再撤销旧补丁 ([bcc11a8](https://github.com/qsy123-coder/JASM/commit/bcc11a84263adba9d198bb29f01315c14da7477d))
* **oil-gloss:** 全部不包时关闭油光 ([261e007](https://github.com/qsy123-coder/JASM/commit/261e007145cb5b0ce4fd2364037aac6216a7377d))
* **oil-gloss:** 到头顶的长发块永远不包油光 ([26f479f](https://github.com/qsy123-coder/JASM/commit/26f479f5288168ade9fa1452841bbeb8cade9e39))
* **oil-gloss:** 发型 Mod 整包跳过油光 ([fa7a1c6](https://github.com/qsy123-coder/JASM/commit/fa7a1c6898540d99e1b2594944a5617d2045a37f))
* **oil-gloss:** 取消按索引区间猜头部 ([fce83bf](https://github.com/qsy123-coder/JASM/commit/fce83bf57487c55d9f587d12729dc6833a4299ec))
* **oil-gloss:** 只包 Component3+ 并排除头部关键词 ([a27946f](https://github.com/qsy123-coder/JASM/commit/a27946f1977d91adbedbbfebfd091c1a0cc93c5e))
* **oil-gloss:** 回退身体组扩张，避免误包材质 ([41a566f](https://github.com/qsy123-coder/JASM/commit/41a566f82c7e9a95cbfdfe3809d4f41d2064edf3))
* **oil-gloss:** 复位被原版热键关成 0 的油光变量 ([ab382b3](https://github.com/qsy123-coder/JASM/commit/ab382b301e5c56016e80f7c478d0932050e4aec2))
* **oil-gloss:** 头发部位提示同步新规则 ([68e01c6](https://github.com/qsy123-coder/JASM/commit/68e01c6ba2d4ad46b8eff9f6256d2444a3ffa21b))
* **oil-gloss:** 头部关键词改为逐 drawcall 判断 ([d620ffc](https://github.com/qsy123-coder/JASM/commit/d620ffcaad34a01b5d269d54c35ccc3b54b8384e))
* **oil-gloss:** 按完整表达式求值可见性 ([d7f98d5](https://github.com/qsy123-coder/JASM/commit/d7f98d5b938c8dc4b6a4c1d11c7c7268bd472b3c))
* **oil-gloss:** 按组件约定排除头部并将 body 变体并入身体组 ([55b8d10](https://github.com/qsy123-coder/JASM/commit/55b8d10948686c94fda75167517d08fb42e78fef))
* **oil-gloss:** 撤销后移除只剩油光行的空菜单 ([c6788ba](https://github.com/qsy123-coder/JASM/commit/c6788bae773adfa2bb446a14d2beec030519dade))
* **oil-gloss:** 撤销哈希兼容包含 namespace 的旧清单 ([8f6457c](https://github.com/qsy123-coder/JASM/commit/8f6457c98656c704ab5cc26e19f48540715ad889))
* **oil-gloss:** 撤销时忽略菜单补的 namespace ([13ba811](https://github.com/qsy123-coder/JASM/commit/13ba811362644f7979f4362b08560d114a11b693))
* **oil-gloss:** 撤销油光后清理作者菜单旁的第二份菜单 ([654c7e0](https://github.com/qsy123-coder/JASM/commit/654c7e053cfed1d7fd44843408ea9ada84cf66d2))
* **oil-gloss:** 旧补丁升级回写清单失败不抛到 UI ([a763fcb](https://github.com/qsy123-coder/JASM/commit/a763fcb0278840e411769026324353759ad9ca34))
* **oil-gloss:** 有油光时强制生成 JASM 菜单 ([97472c9](https://github.com/qsy123-coder/JASM/commit/97472c93fbbbd1f36e75d7056466798d699d2bdb))
* **oil-gloss:** 本体不再替换 ps-t0，避免头发衣物偏色 ([bc3dba8](https://github.com/qsy123-coder/JASM/commit/bc3dba82c0373a0d97d9e3ab64a37e0b3340acbe))
* **oil-gloss:** 本体哈希读取失败时按非 JASM 本体处理 ([9c2ef94](https://github.com/qsy123-coder/JASM/commit/9c2ef94f6a475337d3a9730bd6fcd69668390418))
* **oil-gloss:** 游戏占用本体文件时撤销仍应成功 ([7e3f9d4](https://github.com/qsy123-coder/JASM/commit/7e3f9d43313d207732aada4a6d56daab746b2927))
* **oil-gloss:** 补上缺失的 ResourceEmpty_Normal 定义 ([fb4c1cc](https://github.com/qsy123-coder/JASM/commit/fb4c1cc834e3da796de7917ae59b04b6e467b4b0))
* **oil-gloss:** 身体组包含所有跨下半身的网格 ([866e89e](https://github.com/qsy123-coder/JASM/commit/866e89e9f15dcf0448459beb5564448a4920c794))
* **oil-gloss:** 部位标签识别组件排除与 body 命名 ([865d4b6](https://github.com/qsy123-coder/JASM/commit/865d4b6a6c2c8e38cf1ed595bd7b7a5b1ec43a88))
* **oil-gloss:** 重打补丁时复位分组开关 ([df15a5b](https://github.com/qsy123-coder/JASM/commit/df15a5b2c9ba2b106300c11a01664fedadb57dff))
* **oil-gloss:** 默认不包手套网格，修复手臂金属反光 ([4e78a19](https://github.com/qsy123-coder/JASM/commit/4e78a196e4c212c6fb9842e2d6794d0daac83410))
* **oil-gloss:** 默认排除贴花与眼睛等叠加网格 ([e0fea0e](https://github.com/qsy123-coder/JASM/commit/e0fea0ef308eddf5e05288d4f0d81ade295566bc))
* **overlay:** 初始化失败时提示真实原因 ([2ed3604](https://github.com/qsy123-coder/JASM/commit/2ed360429f5a0c65399b625db102b3389a59186d))
* **release:** 移除配置不支持的 changelog-types ([25d81a6](https://github.com/qsy123-coder/JASM/commit/25d81a647d1c82057dfacbda5fc29a902e3b49ad))
* **tests:** 避免初始化测试覆盖全局 Log.Logger 导致并行串扰 ([6b1d6d9](https://github.com/qsy123-coder/JASM/commit/6b1d6d94c265e437934948affdea62c81b757fbf))
* **uhd-mapper:** GetResource/GetImmediateContext 返回 void，不能套 SUCCEEDED ([65839b3](https://github.com/qsy123-coder/JASM/commit/65839b3bb5503e3ebe06b6c0ae297f6c7002433d))
* **uhd-mapper:** Unmap 前读取映射内存，实时描述 + SEH 兜底防崩溃 ([bb37494](https://github.com/qsy123-coder/JASM/commit/bb37494f36f12487336ef7d653431eb098b31517))
* **uhd-mapper:** 修正 ID3D11DeviceContext vtable 索引（Map=14/Unmap=15/Copy=46..48） ([64837ef](https://github.com/qsy123-coder/JASM/commit/64837ef434a5e8c49076e7f05260f242d16a371c))
* **uhd-mapper:** 允许同为 8 位 UNORM 的跨族替换 ([3a0e1e5](https://github.com/qsy123-coder/JASM/commit/3a0e1e53eeb06c54da31554b8e2b2ee57f1557be))
* **uhd-mapper:** 回填 SRV 信息时保留替换标记 ([0e82687](https://github.com/qsy123-coder/JASM/commit/0e8268785aa570875548a6d209df0c1d6a4ec4a5))
* **uhd-mapper:** 学习模式缓冲区拷贝加 SEH 兜底并清理复用指针 ([d706f42](https://github.com/qsy123-coder/JASM/commit/d706f425f7d16e29c590bedc2fb51c8a42c57bc7))
* **uhd-mapper:** 学习身份改用 StartIndexLocation 并输出 IB hash 候选 ([3a25a15](https://github.com/qsy123-coder/JASM/commit/3a25a15918328fe981e398b0fb49361a8bdaf5b6))
* **uhd-mapper:** 替换纹理按原始 SRV 格式创建 ([591ce29](https://github.com/qsy123-coder/JASM/commit/591ce295894824772f070ba2fd95bf8237e1c051))
* **uhd-mapper:** 补上 BC7 sRGB 判定 ([d6fab33](https://github.com/qsy123-coder/JASM/commit/d6fab33b926f667a1f92e2e8476e17589cf40449))
* **uhd-mapper:** 贴图 hash 增加 512MB 读取上限 ([76fe48c](https://github.com/qsy123-coder/JASM/commit/76fe48cfaf2fe3af684755a2aba0be321377f790))
* **uhd-mapper:** 跨族替换按 sRGB 语义判定 ([0556a79](https://github.com/qsy123-coder/JASM/commit/0556a792469e81dfc0be63c86b119d8ff58937e0))
* **uhd:** UHD 映射导入递归处理子目录 ini ([a6f09f0](https://github.com/qsy123-coder/JASM/commit/a6f09f06539da43ca32097ff640fdbe11422a241))
* **uhd:** 不再把共享贴图变体当作 UHD 别名 ([28a4a25](https://github.com/qsy123-coder/JASM/commit/28a4a254041c13442869af93e9bbf5cfeb8316a6))
* **uhd:** 仅一键学习时注入映射 DLL ([475c05e](https://github.com/qsy123-coder/JASM/commit/475c05e2f9813c25264aaab4f21316310602f04a))
* **uhd:** 体检状态改为待核对 ([75f9c3c](https://github.com/qsy123-coder/JASM/commit/75f9c3cc95785571ba69524806b348e9e2f0b2e3))
* **uhd:** 学习目标改用主列表已启用的 Mod ([c461dcc](https://github.com/qsy123-coder/JASM/commit/c461dcc2354681bb895bdf39fb93dd06235364f9))
* **uhd:** 导入区分已是最新与无匹配 ([f145dd7](https://github.com/qsy123-coder/JASM/commit/f145dd7c3269cd4c9f5cf3e17ace9be07cb51bbb))
* **uhd:** 日常注入启动不再注入映射 DLL ([51e8e59](https://github.com/qsy123-coder/JASM/commit/51e8e5919ff5ec3dcf15453b73792cf430bdbcb0))
* **uhd:** 段头允许同行注释，否则整份 ini 解析不出段 ([620f1c5](https://github.com/qsy123-coder/JASM/commit/620f1c5f2fe4e2b44853cb0f1ec155d54fb60a56))
* **uhd:** 清单忽略可能过期的 _UHD_ 段配对 ([02386aa](https://github.com/qsy123-coder/JASM/commit/02386aac7052c217ac59196da8df9f283b2cf78a))
* **uhd:** 清单排除 _UHD_ 段已覆盖的 hash ([d122070](https://github.com/qsy123-coder/JASM/commit/d122070ce081c48843e3e424cd304efa20fe0870))
* **uhd:** 清单构建递归读取子目录 ini 并按 ini 目录解析 DDS ([e5d079b](https://github.com/qsy123-coder/JASM/commit/e5d079b8a911f766fd7e11a21b56eb1c296f6571))
* **uhd:** 清单解析支持带同行注释的段头 ([85a4292](https://github.com/qsy123-coder/JASM/commit/85a4292eb3da36a4c748703a33cdd7bba8463ba4))

## [2.35.1](https://github.com/qsy123-coder/JASM/compare/v2.35.0...v2.35.1) (2026-10-26)


### Bug Fixes

* **mods:** 拖拽安装剥到带 ini 的那一层并改叫包名 ([418e14a](https://github.com/qsy123-coder/JASM/commit/418e14a10695bd6e501874d25d911a159e2db04c))
* **mods:** 拖拽安装改用 ResolveInstallRoot 定落盘根 ([c2a693b](https://github.com/qsy123-coder/JASM/commit/c2a693ba1a147f12cf8d24b2dc7035e4a14baa34))
* **mods:** 解压目录名不再带容器扩展名 ([3fb2fef](https://github.com/qsy123-coder/JASM/commit/3fb2fefaf48c3cef568cb35693462a7f1171af48))


### Tests

* **mods:** 覆盖拖拽安装落盘根的实机形状 ([7a4d898](https://github.com/qsy123-coder/JASM/commit/7a4d8985c8a9b8a6a09fbb6584a7b50d62f9c306))
* **mods:** 覆盖解压目录名的扩展名剥离 ([39b3ed6](https://github.com/qsy123-coder/JASM/commit/39b3ed610d51169aabdca8784dd1c02633d5f853))

## [2.35.0](https://github.com/qsy123-coder/JASM/compare/v2.34.0...v2.35.0) (2026-10-26)


### Features

* **overlay:** Mod 行新增删除图标与确认卡 ([7168c03](https://github.com/qsy123-coder/JASM/commit/7168c0376d529b9e7b1c178de93b7173590f6fee))
* **overlay:** 三档尺寸改为 380/460/520 并移除修复页专用尺寸 ([3e4c654](https://github.com/qsy123-coder/JASM/commit/3e4c654e202c0fb5533ab8cde8df892e10da9a00))
* **overlay:** 修复页恢复尺寸下拉可用并更新尺寸注释 ([b4875ca](https://github.com/qsy123-coder/JASM/commit/b4875ca04c3bd83b770987f3af81564316aa4fd1))
* **overlay:** 修复页支持拖放并落点切回 Mod 页 ([0a61dfd](https://github.com/qsy123-coder/JASM/commit/0a61dfda56e3875a231a109ff7be5e96d406731f))
* **overlay:** 删除入口与确认卡期间的拖放守卫 ([668b6bd](https://github.com/qsy123-coder/JASM/commit/668b6bd6d7db935ccc1acd879ab4cc10810d5efe))
* **overlay:** 删除确认期间屏蔽导航热键 ([9c8275f](https://github.com/qsy123-coder/JASM/commit/9c8275f229abe662ba91ae2771c73462c89f6a24))
* **overlay:** 持久化自定义唤出热键 ([178d572](https://github.com/qsy123-coder/JASM/commit/178d5721a45156691c2e7a22eaa54d875aa39eee))
* **overlay:** 按键映射面板默认折叠，安装后不再自动展开 ([fc1b1fa](https://github.com/qsy123-coder/JASM/commit/fc1b1fa630c68024e983534dd02d00ce6163ccdc))
* **overlay:** 支持探测候选热键可用性 ([c047e88](https://github.com/qsy123-coder/JASM/commit/c047e884bc7a17a6c1558278573188bce0585406))
* **overlay:** 支持自定义热键、热键换绑与直接打开浮窗 ([5621e4e](https://github.com/qsy123-coder/JASM/commit/5621e4ef7b304539c00a4250aae49749fbcad993))
* **overlay:** 新增删除 Mod 的确认与回收站流程 ([1eb51a8](https://github.com/qsy123-coder/JASM/commit/1eb51a84668521fab5c7dd268441f7eefe053c2a))
* **overlay:** 补充打开浮窗按钮中文文案 ([2061f18](https://github.com/qsy123-coder/JASM/commit/2061f18bdda9fbbca5285a6eb39665f384edd96f))
* **overlay:** 补充打开浮窗按钮英文文案 ([7906bd8](https://github.com/qsy123-coder/JASM/commit/7906bd8963330b63fe1308c2914f91023f8f2ec1))
* **overlay:** 角色概览工具栏新增打开浮窗按钮 ([7c5a46f](https://github.com/qsy123-coder/JASM/commit/7c5a46f39385e9810f1f89046d78d73b644c947c))
* **overlay:** 角色概览页新增打开浮窗命令 ([5e04f64](https://github.com/qsy123-coder/JASM/commit/5e04f64715358771d0db48453166166fb058dfa2))
* **overlay:** 记录修复页是否已初始化大档 ([81353ff](https://github.com/qsy123-coder/JASM/commit/81353ff9de3916a15d46de922c18f87191e90f9a))
* **overlay:** 设置页新增浮窗快捷键区块 ([52e427e](https://github.com/qsy123-coder/JASM/commit/52e427ef102f9772fb1b0ae2d5ba685ce193add7))
* **overlay:** 设置页新增热键录制与冲突提示 ([a01c815](https://github.com/qsy123-coder/JASM/commit/a01c8152e3989f16924a67c366330e7743df6240))
* **overlay:** 首次进入修复页自动选大档 ([3967bfe](https://github.com/qsy123-coder/JASM/commit/3967bfe9b135eaaceb2b666123abded47c1a4a6c))
* **wuwa-fixer:** 修复页尺寸切换、滚动与拖放守卫 ([85f2f2f](https://github.com/qsy123-coder/JASM/commit/85f2f2f3cdc1a73c3178ed4b58b23ef4bf5be465))
* **wuwa-fixer:** 内嵌 CLI 与配置释放到本地应用数据 ([5fb003b](https://github.com/qsy123-coder/JASM/commit/5fb003b51b2278a8d14d44f6c23ef7cb7c4c0e45))
* **wuwa-fixer:** 固化 CLI 版本、内嵌资源名与释放标记 ([94b4b52](https://github.com/qsy123-coder/JASM/commit/94b4b52c2488d7aa789c4492ba90c01ce011b27e))
* **wuwa-fixer:** 备份扫描、回滚与清理后台服务 ([43825e2](https://github.com/qsy123-coder/JASM/commit/43825e270ed23229fc606a7614b5eb210ff4a5e9))
* **wuwa-fixer:** 执行 CLI 并解析 NDJSON 进度 ([eb455ec](https://github.com/qsy123-coder/JASM/commit/eb455ec1490dbfd77fc8f18163b9d4f9e09eef41))
* **wuwa-fixer:** 持久化修复开关与子页状态 ([422e152](https://github.com/qsy123-coder/JASM/commit/422e1524c8f99fd30dfb363605e8e480abd26cc3))
* **wuwa-fixer:** 新增 .BAK 扫描与按时间戳分组 ([930ce7d](https://github.com/qsy123-coder/JASM/commit/930ce7d313c6a0085b56de7d68c12f58bdf35b86))
* **wuwa-fixer:** 新增 CLI 启动参数构造 ([2f04c14](https://github.com/qsy123-coder/JASM/commit/2f04c14a2b20016aa45285c9187e8901fe7ba987))
* **wuwa-fixer:** 新增 CLI/配置释放决策 ([dd9eb42](https://github.com/qsy123-coder/JASM/commit/dd9eb4209eab9c9c099fc3fbee5fcb307655fcef))
* **wuwa-fixer:** 新增 NDJSON 事件解析 ([00f7529](https://github.com/qsy123-coder/JASM/commit/00f752929366ba69696c8037838789e6135ea86e))
* **wuwa-fixer:** 新增上游版本号解析与比较 ([f85f46a](https://github.com/qsy123-coder/JASM/commit/f85f46a995c19764e0f8ae7c7060bdf9b36b5d3c))
* **wuwa-fixer:** 新增五个修复开关及互斥归一 ([ecf5a8c](https://github.com/qsy123-coder/JASM/commit/ecf5a8cdcfebef528d98f03484498ab8849730a2))
* **wuwa-fixer:** 新增修复任务模型 ([fb07395](https://github.com/qsy123-coder/JASM/commit/fb073950f2bebfab368aa37c4e6843df9b5e98d4))
* **wuwa-fixer:** 新增修复结果判定 ([2c1a1f9](https://github.com/qsy123-coder/JASM/commit/2c1a1f951fa7b2b8cd0cc03980e82b847fc62b79))
* **wuwa-fixer:** 新增修复配置校验 ([d84a3ca](https://github.com/qsy123-coder/JASM/commit/d84a3ca334de5fa19d25be685c9fce57bcdf6f1e))
* **wuwa-fixer:** 新增可勾选的修复目标项 ([ab596c2](https://github.com/qsy123-coder/JASM/commit/ab596c271fc324ea97ab316334f81a439604e08d))
* **wuwa-fixer:** 新增可跨浮窗隐藏的修复任务会话 ([eb60a8c](https://github.com/qsy123-coder/JASM/commit/eb60a8ce3a89db53a4fc65eb8e238e3630c9eb1b))
* **wuwa-fixer:** 新增回滚执行与备份清理 ([68e7e3e](https://github.com/qsy123-coder/JASM/commit/68e7e3e2cd40a7d529a50f27d519bc8df885b650))
* **wuwa-fixer:** 新增回滚计划生成 ([fc65a50](https://github.com/qsy123-coder/JASM/commit/fc65a50e337a599f5820b07e07e2c7dcb90b25bf))
* **wuwa-fixer:** 新增回滚路径护栏 ([d8969e5](https://github.com/qsy123-coder/JASM/commit/d8969e599b135349976bb0e3dba55afc4f1f3db8))
* **wuwa-fixer:** 新增浮窗修复/回滚视图模型 ([6dbbdfe](https://github.com/qsy123-coder/JASM/commit/6dbbdfea41885deb7029f6cebf18eb2738291e30))
* **wuwa-fixer:** 新增还原点展示项 ([cc0af79](https://github.com/qsy123-coder/JASM/commit/cc0af79a2d1db388a7af6f36bf6d6b6adaa6b5a5))
* **wuwa-fixer:** 新增配置更新源与主机白名单 ([a874b7d](https://github.com/qsy123-coder/JASM/commit/a874b7d8a2553a265237b575befee84a9f83305b))
* **wuwa-fixer:** 新增配置静默检查节流 ([71deee4](https://github.com/qsy123-coder/JASM/commit/71deee43f9f201e56fae418699cee3b36c3cfe86))
* **wuwa-fixer:** 注册修复服务与配置更新 HttpClient ([9dcbdcd](https://github.com/qsy123-coder/JASM/commit/9dcbdcd6d913e39a012f312b054f203838a7cee6))
* **wuwa-fixer:** 浮窗接入修复服务、页签尺寸与目标刷新 ([033dcdb](https://github.com/qsy123-coder/JASM/commit/033dcdba4f2d7634840db42f21f7d1b7f6c6e73a))
* **wuwa-fixer:** 浮窗新增修复页签与修复/回滚面板 ([6161060](https://github.com/qsy123-coder/JASM/commit/61610607a75743d9118bb8821e6488f5003f03d2))
* **wuwa-fixer:** 组合引擎释放、配置与单 Mod 执行 ([31334f3](https://github.com/qsy123-coder/JASM/commit/31334f3a8dec251b63e2bcff39f77dd6d849a7c0))
* **wuwa-fixer:** 补充修复页中文文案 ([39a1b5d](https://github.com/qsy123-coder/JASM/commit/39a1b5d0d2906b81c134419aa5f4c4a866574c2d))
* **wuwa-fixer:** 补充修复页英文文案 ([2bd859c](https://github.com/qsy123-coder/JASM/commit/2bd859c4469824100bacc49d57c99b5b69d48113))
* **wuwa-fixer:** 转交修复服务并在修复页屏蔽导航热键 ([5148b1f](https://github.com/qsy123-coder/JASM/commit/5148b1f7dcd553d477820e7202bd1782ec9a3cc0))
* **wuwa-fixer:** 配置读取、检查与手动更新 ([907ec0f](https://github.com/qsy123-coder/JASM/commit/907ec0ff2dc3fbb492dd22e277ed6c675b12cb65))


### Bug Fixes

* **build:** 取修复引擎脚本在 CI 的 GBK 控制台下改用 UTF-8 输出 ([2c8d78c](https://github.com/qsy123-coder/JASM/commit/2c8d78cc72673a9ea792f0dd79c8593b691d430d))


### Documentation

* **overlay:** 同步修复 PRD 的三档尺寸条款（v1.1） ([b3416ce](https://github.com/qsy123-coder/JASM/commit/b3416cef75cf22e0aaaec81f15823f758f08b475))
* **overlay:** 新增删除 Mod PRD（浮窗内确认、回收站） ([e0ad19d](https://github.com/qsy123-coder/JASM/commit/e0ad19dbcfe2ab36b8a56cb632a1576e3c2cfdeb))
* **overlay:** 新增概览页打开浮窗与自定义快捷键 PRD ([f217bc8](https://github.com/qsy123-coder/JASM/commit/f217bc8afe201b93557134ade94127b9dad579cf))
* **overlay:** 新增浮窗体验调整 PRD（拖放/尺寸/按键映射） ([2755ed3](https://github.com/qsy123-coder/JASM/commit/2755ed3a169b1e72bd16614df25059f5402907e4))
* **wuwa-fixer:** 新增上游 GPL-3.0 组件声明 ([d1a10e9](https://github.com/qsy123-coder/JASM/commit/d1a10e94e8bbd921d91645cdb495d7ee245eb6aa))
* **wuwa-fixer:** 新增浮窗 Mod 修复 PRD ([c0fe9a6](https://github.com/qsy123-coder/JASM/commit/c0fe9a69ca906481fb4d3960604d688064e85c2d))


### Tests

* **wuwa-fixer:** 覆盖 CLI 参数与特殊路径 ([6adce57](https://github.com/qsy123-coder/JASM/commit/6adce57c1c3ac1d782610fecf55c6949fa259de8))
* **wuwa-fixer:** 覆盖 NDJSON 事件容错 ([eb36111](https://github.com/qsy123-coder/JASM/commit/eb3611188c86620dd2ae08760ed66e679283e56c))
* **wuwa-fixer:** 覆盖修复开关互斥与参数映射 ([6eb1632](https://github.com/qsy123-coder/JASM/commit/6eb16325111f8fe39ac5089e514f9194c8544d09))
* **wuwa-fixer:** 覆盖修复结果判定 ([85d877c](https://github.com/qsy123-coder/JASM/commit/85d877c6ce22212c4f82dbc5ad206aedf291a609))
* **wuwa-fixer:** 覆盖回滚执行与预检 ([c995dba](https://github.com/qsy123-coder/JASM/commit/c995dbab442a098359a8746929fc9ecc7149adbc))
* **wuwa-fixer:** 覆盖回滚计划语义 ([ab472da](https://github.com/qsy123-coder/JASM/commit/ab472dae8f97f9ef605f8a0285c8f859550ca8b5))
* **wuwa-fixer:** 覆盖备份命名与分组统计 ([54d5fc9](https://github.com/qsy123-coder/JASM/commit/54d5fc98049dddfd0b2834e5902ba667a9df3644))
* **wuwa-fixer:** 覆盖更新源白名单 ([2722740](https://github.com/qsy123-coder/JASM/commit/27227408c989a53c824697c9f17c29c647ae17d8))
* **wuwa-fixer:** 覆盖版本号解析与比较 ([f59e2b0](https://github.com/qsy123-coder/JASM/commit/f59e2b0dc69f5d7db51d728dad6297896c8016e3))
* **wuwa-fixer:** 覆盖路径越界与大小写 ([0408efe](https://github.com/qsy123-coder/JASM/commit/0408efe0b13d209988ea5dc3fa7b49d2c4bee245))
* **wuwa-fixer:** 覆盖配置校验分支 ([101335e](https://github.com/qsy123-coder/JASM/commit/101335e0d7c8a60dd880b5c91ccec9664c4fc707))
* **wuwa-fixer:** 覆盖释放决策 ([2750ec5](https://github.com/qsy123-coder/JASM/commit/2750ec531926dd6f8e8a97013cc9f19f27d9054f))
* **wuwa-fixer:** 覆盖静默检查节流 ([767684a](https://github.com/qsy123-coder/JASM/commit/767684a23616ded3db8a730b11db97be4d80582d))
* **wuwa-fixer:** 锁定内嵌资源名契约 ([46de479](https://github.com/qsy123-coder/JASM/commit/46de4792efae825f403ce1269def224c4ef0ea26))


### Build System

* **wuwa-fixer:** 发布前准备修复引擎资源并附带第三方声明 ([2944eb9](https://github.com/qsy123-coder/JASM/commit/2944eb9b52745ec2317dd2d303bb398d47570778))
* **wuwa-fixer:** 将 CLI 与配置作为内嵌资源打包 ([c58829e](https://github.com/qsy123-coder/JASM/commit/c58829ed0dd46cbb1c2c85dceaf47a695c3d0993))
* **wuwa-fixer:** 忽略已下载的内嵌资源目录 ([29a9a10](https://github.com/qsy123-coder/JASM/commit/29a9a101283d1678fb36cb07c1d9bbf3880c79cd))
* **wuwa-fixer:** 新增 CLI 与配置下载脚本（固定版本与 SHA256） ([19ea32b](https://github.com/qsy123-coder/JASM/commit/19ea32bdc7e77416c67a54233b1e87e9faf0029f))

## [2.34.0](https://github.com/qsy123-coder/JASM/compare/v2.33.0...v2.34.0) (2026-10-22)


### Features

* **gallery:** Mod 卡片暴露「已看过」状态 ([6dff7d7](https://github.com/qsy123-coder/JASM/commit/6dff7d719118fe9848d730501026f2cd346f0eb8))
* **gallery:** Mod 模型带上 SeenAt ([e3abf29](https://github.com/qsy123-coder/JASM/commit/e3abf2979bbc5c3b8f0dbfef82a662dab904a0f6))
* **gallery:** 卡片显示「已看过」角标 ([82da960](https://github.com/qsy123-coder/JASM/commit/82da96080b5cd491599dba3b036cabe1462fd33c))
* **gallery:** 画廊卡片同步「已看过」角标 ([be00190](https://github.com/qsy123-coder/JASM/commit/be00190bc83140b4af1cef019fa0076576cd0c34))
* **mods:** Mod 设置 JSON 映射 SeenAt ([bfd3ec7](https://github.com/qsy123-coder/JASM/commit/bfd3ec764d09bd3323b76294ecb57d7eb6375a40))
* **mods:** Mod 设置新增 SeenAt（已看过时间戳） ([00524b1](https://github.com/qsy123-coder/JASM/commit/00524b15256886c7cb1fe602d77d8281681c4525))
* **mods:** 单选模式下新装的 Mod 保持未启用 ([6a85544](https://github.com/qsy123-coder/JASM/commit/6a8554473d6b3040ec1016069ca18df0f43a5244))
* **mods:** 安装向导在单选模式下装完不启用新 Mod ([9e7e41a](https://github.com/qsy123-coder/JASM/commit/9e7e41ae83096f75481e2ffe9178a63661602f7f))
* **mods:** 拖拽失败提示新增「磁盘空间不足」 ([11fd152](https://github.com/qsy123-coder/JASM/commit/11fd1526a813499abfbcd05297aa307a45dc1e98))
* **mods:** 支持写入 SeenAt ([409467f](https://github.com/qsy123-coder/JASM/commit/409467f3f7e906d20479d3c5cc8bae2c668c0e0c))
* **mods:** 新增「新 Mod 是否自动启用」的统一判据 ([02e7e7c](https://github.com/qsy123-coder/JASM/commit/02e7e7ca99c4f753284399afbddd08bdee80ff07))
* **mods:** 补「磁盘空间不足」中文提示 ([3ae4ca3](https://github.com/qsy123-coder/JASM/commit/3ae4ca3e784503fd965ddbc1c0eeb781cdd449f9))
* **mods:** 补「磁盘空间不足」英文提示 ([fe1d928](https://github.com/qsy123-coder/JASM/commit/fe1d92810e6f1bc20638060c0a3d974903fb827d))
* **overlay:** Mod 行暴露 NSFW 标记状态 ([89f776c](https://github.com/qsy123-coder/JASM/commit/89f776ca58445ec0f47e11c4da42b80a2363708d))
* **overlay:** 声明截图所需的 GDI 与窗口函数 ([2c2af30](https://github.com/qsy123-coder/JASM/commit/2c2af30efda07b73c389feb3e302af25f5b71e3a))
* **overlay:** 截图、行内按键面板、尺寸档位、中键已看过与「下一个」 ([d979985](https://github.com/qsy123-coder/JASM/commit/d9799853c181206e5a92ff69f1d2a125f2ce9262))
* **overlay:** 接住行的右键，转成标记切换 ([cf7d4f7](https://github.com/qsy123-coder/JASM/commit/cf7d4f79ba5dbd7d1ff39eb9fa9c3f4aaf167d60))
* **overlay:** 新增 NSFW 标记名单（Core 纯逻辑） ([cdca8d2](https://github.com/qsy123-coder/JASM/commit/cdca8d2d59c4d2bbd443d67170578aa4da77920b))
* **overlay:** 新增截图区域计算（物理像素、任意方向、夹取） ([cefaeb5](https://github.com/qsy123-coder/JASM/commit/cefaeb575129252d18fd1ad702e6c8ae47489fc5))
* **overlay:** 新增截图抓屏与 PNG 落盘服务 ([828416e](https://github.com/qsy123-coder/JASM/commit/828416e181e22d5cfc26df9471ab62403faa3a71))
* **overlay:** 新增截图文件名清洗与重名序号 ([84977e9](https://github.com/qsy123-coder/JASM/commit/84977e9ccecf636ac32b49a611fd541f9309c24a))
* **overlay:** 新增截图框选遮罩窗口 ([65870ac](https://github.com/qsy123-coder/JASM/commit/65870ac8a7ebcbeaec66aa33e1d88a481911be9f))
* **overlay:** 新增截图热键候选（Ctrl+Alt+S 起，逐级回退） ([2d3b9a5](https://github.com/qsy123-coder/JASM/commit/2d3b9a5aa482ffb97f38b234cfa9be53a71b96b4))
* **overlay:** 新增浮窗小/中/大三档尺寸 ([4a5b519](https://github.com/qsy123-coder/JASM/commit/4a5b519de4c72b4ee826d9cff7e647ab19e55d9d))
* **overlay:** 框选遮罩的拖框、取消与物理坐标换算 ([826dca6](https://github.com/qsy123-coder/JASM/commit/826dca69ffbca3596fc92255a2dd00f03cafa780))
* **overlay:** 注册截图热键并回报实际生效键 ([1f87f28](https://github.com/qsy123-coder/JASM/commit/1f87f281f4038bd032f12a67c355838d0211716e))
* **overlay:** 注册浮窗截图服务 ([f9a0046](https://github.com/qsy123-coder/JASM/commit/f9a0046aa9e7f9e40dcaa2f2d530390c119c79f8))
* **overlay:** 浮窗加截图入口、尺寸下拉、行内按键面板与状态行配色 ([e437810](https://github.com/qsy123-coder/JASM/commit/e4378102211803056eaf1801794fd808610b19f4))
* **overlay:** 浮窗右键打 NSFW 标记并落盘 ([026096f](https://github.com/qsy123-coder/JASM/commit/026096f982c15d9eed4fe4891da59483bfb0c8bc))
* **overlay:** 浮窗截图流程、滚动对齐与中键/下一个手势 ([8633773](https://github.com/qsy123-coder/JASM/commit/8633773eb10061e32cc51454099dcc24b6fcb085))
* **overlay:** 浮窗服务接入截图热键 ([ab4bb8d](https://github.com/qsy123-coder/JASM/commit/ab4bb8dba2c7bb39b1295cf0cafe48747c5efbbd))
* **overlay:** 浮窗行加右键标记与 NSFW 红标 ([9405200](https://github.com/qsy123-coder/JASM/commit/9405200013958ec7475e05e9448398c500f8c0ed))
* **overlay:** 行 VM 增加按键面板与「已看过」状态 ([f4df1b1](https://github.com/qsy123-coder/JASM/commit/f4df1b1f29a165fc957f8e85bbb2cac7d9327bd2))
* **overlay:** 设置新增尺寸档位、截图目录与记忆区域 ([3a1ef0a](https://github.com/qsy123-coder/JASM/commit/3a1ef0a12f52256289fbe28598d8a46cc43200e1))
* **settings:** 浮窗截图目录与清除记忆区域 ([c728f68](https://github.com/qsy123-coder/JASM/commit/c728f688c0cc25972588037ee1b09ffd90831b06))
* **settings:** 设置页新增「浮窗截图」区块 ([c6620a3](https://github.com/qsy123-coder/JASM/commit/c6620a3aba19815fbe814ee981feefe67c84cbda))


### Bug Fixes

* **mods:** 判出 7-Zip 的磁盘满失败，不再一律当包损坏 ([a059054](https://github.com/qsy123-coder/JASM/commit/a059054cfb4b72a0b954b112dd9482ac98e1ab9b))
* **mods:** 解压临时目录清理不再被 DirectoryNotFoundException 打断 ([9e1628d](https://github.com/qsy123-coder/JASM/commit/9e1628d58d0a4198b9c596fbf0b415997287b326))
* **mods:** 解压失败原因新增「磁盘空间不足」 ([c5f999f](https://github.com/qsy123-coder/JASM/commit/c5f999f2cfe0f2284eaeba31c22dd45992618ebc))
* **mods:** 解压失败时量目标盘剩余空间，供判磁盘满 ([13e116e](https://github.com/qsy123-coder/JASM/commit/13e116e01db017e2968060398a30d150353b54af))


### Miscellaneous

* **overlay:** 刷新协调器补一条日志 ([4c1fde1](https://github.com/qsy123-coder/JASM/commit/4c1fde10535b9747ca26a136c6169747255cf719))


### Documentation

* **overlay:** 浮窗截图与按键面板 PRD ([bb3250b](https://github.com/qsy123-coder/JASM/commit/bb3250b5d5b856429a3de87467d4b74264848497))


### Tests

* **mods:** 覆盖磁盘满判据（含真 7-zip 原文） ([1e1eee6](https://github.com/qsy123-coder/JASM/commit/1e1eee6ef941ee11f21ce4c24dc6afb0be1d72d2))
* **overlay:** 补 NSFW 标记名单的用例 ([abe19b7](https://github.com/qsy123-coder/JASM/commit/abe19b78a7f0fa3c5b5b5100b2e415c74260bbe4))
* **overlay:** 覆盖「已看过」旧名单迁移 ([001cc4c](https://github.com/qsy123-coder/JASM/commit/001cc4c777e47f797e59faaca4ba5af0521f0277))
* **overlay:** 覆盖截图区域计算 ([fd9fd40](https://github.com/qsy123-coder/JASM/commit/fd9fd40aba0328907ecc7e8616799aabe84c61c0))
* **overlay:** 覆盖截图文件名清洗与重名 ([9064f4c](https://github.com/qsy123-coder/JASM/commit/9064f4c83006976ff558f07b706c2e8853848beb))
* **overlay:** 覆盖截图热键候选回退 ([e5f16fe](https://github.com/qsy123-coder/JASM/commit/e5f16fe0aa2fafed47e5ff775a09f11fbca63fbe))
* **overlay:** 随列表排序变化更新用例 ([0e42f2b](https://github.com/qsy123-coder/JASM/commit/0e42f2be647102108910d184cd1b601372983404))


### Code Refactoring

* **overlay:** 列表不再把已启用项前移 ([347bd47](https://github.com/qsy123-coder/JASM/commit/347bd478c1072860d443a313e57ba002af5886ab))
* **overlay:** 标记名单抽成通用基类并迁移旧「已看过」名单 ([58e2333](https://github.com/qsy123-coder/JASM/commit/58e23330015886176f3f8fdce66aca3ffadf0acc))

## [2.33.0](https://github.com/qsy123-coder/JASM/compare/v2.32.0...v2.33.0) (2026-10-09)


### Features

* **diagnostics:** 启动时把「这份进程提没提权」记进日志 ([faac2ce](https://github.com/qsy123-coder/JASM/commit/faac2ce74e598436c6b735b6c66e47ed55220933))
* **diagnostics:** 拖拽探针 ([e42ebd9](https://github.com/qsy123-coder/JASM/commit/e42ebd967dd9da252d0791a9dcd30347de6a9acb))
* **diagnostics:** 拖拽自检的纯逻辑：三档权限关系与五档结论 ([7032b38](https://github.com/qsy123-coder/JASM/commit/7032b38c6d086b93def6b6fdd06d59ea2e814844))
* **diagnostics:** 拖拽自检的采集与结论组装 ([68bd7dc](https://github.com/qsy123-coder/JASM/commit/68bd7dc495c5789ba166e83b27c66919a18e074c))
* **diagnostics:** 概览页接上拖拽探针，Drop 日志补上 formats ([0d10787](https://github.com/qsy123-coder/JASM/commit/0d10787648729dacfc8e28b61b21d7c82f348192))
* **diagnostics:** 横幅按档位分文案，反方向那档给的是「去做自检」 ([994c71b](https://github.com/qsy123-coder/JASM/commit/994c71b42cd5dc2fda710ef29fe7d312f6096e95))
* **diagnostics:** 横幅的动作按钮按档位换含义（切回普通权限 / 做拖拽自检） ([a3c2014](https://github.com/qsy123-coder/JASM/commit/a3c20145f7878145a1245e1bdb326b2e37937a8b))
* **diagnostics:** 窗口根接上拖拽探针 ([72a6a2b](https://github.com/qsy123-coder/JASM/commit/72a6a2b77f290c67cc8e922cef9b197b90bfc37f))
* **dragdrop:** OLE 落点互操作层（自有 IDropTarget 与注册/注销） ([de7941c](https://github.com/qsy123-coder/JASM/commit/de7941cc649b77e2ed05a642abe96a4127e3634c))
* **dragdrop:** 加 GetCursorPos（手写互操作，不引 CsWin32 的 POINT 类型） ([c9bfc15](https://github.com/qsy123-coder/JASM/commit/c9bfc154ebb59d8f5c0e0ee652bb79e7abef2fe0))
* **dragdrop:** 启动后在主窗口挂拖放通道 ([d2e1991](https://github.com/qsy123-coder/JASM/commit/d2e1991b847b8d5e08b9656598d09c4d44333ef5))
* **dragdrop:** 启动后在主窗口挂落点探针 ([bf9e084](https://github.com/qsy123-coder/JASM/commit/bf9e08424ebc8a682aa7486ceb2a0203a3c9a294))
* **dragdrop:** 往拖拽数据对象里写"光标旁那行说明文字" ([a58dd1e](https://github.com/qsy123-coder/JASM/commit/a58dd1eedfd7f64f7baf2b2d42e12681d350dbb4))
* **dragdrop:** 拖放投递通道（门禁 + 坐标换算 + 命中测试 + 路由） ([b806e63](https://github.com/qsy123-coder/JASM/commit/b806e6310f95900ceb6c9320069f52d3b39c0c67))
* **dragdrop:** 接上拖拽图像管理器（那颗跟着光标走的文件图标） ([0363fad](https://github.com/qsy123-coder/JASM/commit/0363fadfdde973eb6ae342162a6abc5e45f34d0a))
* **dragdrop:** 概览页接上外部拖放通道 ([37cc189](https://github.com/qsy123-coder/JASM/commit/37cc189ebb9c92d9644456faf44dcd30a08ce61f))
* **dragdrop:** 概览页接上毛玻璃提示层 ([0a2b3e9](https://github.com/qsy123-coder/JASM/commit/0a2b3e9dbc6d4d54fc5c9802c0c8c9d3ca8f06d3))
* **dragdrop:** 概览页认不出角色时直接装到「其它角色」，不再弹框 ([25e8407](https://github.com/qsy123-coder/JASM/commit/25e840741c3e37fe7ae8ba336a67ff17f1e57a0a))
* **dragdrop:** 浮窗接上"自动识别角色"那行光标说明 ([dfc1739](https://github.com/qsy123-coder/JASM/commit/dfc1739a09bbcadfee476b0ba75d24f3bb5abc1f))
* **dragdrop:** 浮窗接上外部拖放通道 ([b087285](https://github.com/qsy123-coder/JASM/commit/b0872852dcf822d6df2b8f7151eb2d1ff952b183))
* **dragdrop:** 自有 OLE 落点实现，拖拽中顺带记录窗口树 ([cb2cc3b](https://github.com/qsy123-coder/JASM/commit/cb2cc3b0cc51d93485c85615d147db810e6188f9))
* **dragdrop:** 落点探针——只注册不接管，记注册结果与窗口树 ([7835e12](https://github.com/qsy123-coder/JASM/commit/7835e1284ab80f56d9f6e8823fdcf21bac374fd1))
* **dragdrop:** 落点改为回调式，由通道决定收不收、由页面处理落下 ([6d2216d](https://github.com/qsy123-coder/JASM/commit/6d2216d5d3d4221532c8ca476b9f9d9e278b50d5))
* **dragdrop:** 落点面接口加提示生命周期与说明文字 ([2bddb03](https://github.com/qsy123-coder/JASM/commit/2bddb038a12dbebb26b6de076c647ea5512cb31a))
* **dragdrop:** 落点驱动光标说明文字与拖拽结束通知 ([2a43373](https://github.com/qsy123-coder/JASM/commit/2a433733c6f195da1ea931c70a7d283724eacbb4))
* **dragdrop:** 补 ScreenToClient 与窗口树描述 ([fc1b174](https://github.com/qsy123-coder/JASM/commit/fc1b1743d6884dc73c0ca6e21fe7ba3b9578722c))
* **dragdrop:** 通道驱动落点提示的亮灭，并把说明文字报给落点 ([3a72bef](https://github.com/qsy123-coder/JASM/commit/3a72bef3c9d795370f16a49c0a70119f338cf40a))
* **dragdrop:** 页面侧落点接口（能不能落 + 落下怎么处理） ([1c88411](https://github.com/qsy123-coder/JASM/commit/1c884112eedb5ed1ed1e579454f7792c84c2ecbf))
* **elevation:** 不借 explorer 也能起一份中完整性的自己 ([637b876](https://github.com/qsy123-coder/JASM/commit/637b87650ce8136001de57207e42c51ef602a175))
* **elevation:** 主窗口加常驻的提权提示 ([14b0430](https://github.com/qsy123-coder/JASM/commit/14b0430a6230f1f9c39a6d445fd6d554a7ab2744))
* **elevation:** 主窗口常驻提示的显隐与出路按钮 ([31687e8](https://github.com/qsy123-coder/JASM/commit/31687e86f2f7ca81b2907a4155c655b2368869ad))
* **elevation:** 交接凭条加一个「只看不消费」的查询 ([d9caaf0](https://github.com/qsy123-coder/JASM/commit/d9caaf0d2ee6bca43d649a50b4c74b47e9533fb3))
* **elevation:** 交接凭条的落盘读写 ([69443cc](https://github.com/qsy123-coder/JASM/commit/69443ccabc7dbd1b96f62d062c8b690aa93ff279))
* **elevation:** 以普通权限重启自己 ([7b5b112](https://github.com/qsy123-coder/JASM/commit/7b5b112ba4562169e5353e094d64c500f3092e40))
* **elevation:** 去提权重启的交接凭条协议 ([49a8424](https://github.com/qsy123-coder/JASM/commit/49a84240b55d332c88f399176156d4d9ed7e8355))
* **elevation:** 启动最前面调用降权 ([11c48ff](https://github.com/qsy123-coder/JASM/commit/11c48ff83fabb0ac45af50dfd64dff64a86bc517))
* **elevation:** 启动时把高完整性降为中完整性 ([3a97d0b](https://github.com/qsy123-coder/JASM/commit/3a97d0b0a34b06f1fa717de58579520a6bb45a48))
* **elevation:** 启动时换一份中完整性的自己 ([87cd6cb](https://github.com/qsy123-coder/JASM/commit/87cd6cba1525709f7cb4c7b84142568cb99b2511))
* **elevation:** 启动时若为管理员身份则换一份中完整性的自己 ([9771f24](https://github.com/qsy123-coder/JASM/commit/9771f24e500e4633460c06712137392489f99596))
* **elevation:** 提权判定的唯一出处 ([73f9228](https://github.com/qsy123-coder/JASM/commit/73f92284324438f0dcb3fd4fdfb095e0a4c03fed))
* **elevation:** 提权弹窗给出路，并认领去提权的交接 ([5aefef9](https://github.com/qsy123-coder/JASM/commit/5aefef91c93178ece993b4f71f51414cfb32fe07))
* **elevation:** 查当前会话的 shell 进程 ([301a53c](https://github.com/qsy123-coder/JASM/commit/301a53c9ca055e0e2b01ea1b2b18ee4c7b2a2ba2))
* **elevation:** 请 explorer 代起一个普通权限进程 ([aae3ec7](https://github.com/qsy123-coder/JASM/commit/aae3ec72989580db1cfd96fb10d21988ad02802e))
* **i18n:** zh-cn 补提权相关的文案 ([05f5bf1](https://github.com/qsy123-coder/JASM/commit/05f5bf1d8b41f6edd97e9d34b5dbe9d4742dcbc3))
* **overlay:** 暴露唤出键的注册状态，供自检报告引用 ([13045fe](https://github.com/qsy123-coder/JASM/commit/13045fe0530a7271fe1ea92fc515a6bc04b3d980))
* **overlay:** 浮窗提权时的常驻提示 ([bb6b244](https://github.com/qsy123-coder/JASM/commit/bb6b24434fd61d7f23658c7741616df362b47045))
* **overlay:** 浮窗状态区加一行提权提示 ([f6f91f0](https://github.com/qsy123-coder/JASM/commit/f6f91f0c728af8ced1a6ba082563f2f1f353c132))
* **overlay:** 补一句「这一拖里没有文件」的状态文案 ([30afd83](https://github.com/qsy123-coder/JASM/commit/30afd83ecd2d7c4270a77ff4ceb73fa9283493a3))
* **overlay:** 记录拖拽探针，并在来源没给文件时说明原因 ([85f96fd](https://github.com/qsy123-coder/JASM/commit/85f96fd6c64410f5b0e82ae90bd4673210e359b2))
* **settings:** 拖拽自检的状态、命令与结论落地 ([1d1cef2](https://github.com/qsy123-coder/JASM/commit/1d1cef25821f9c2a1b681a070604d1a41dab3d62))
* **settings:** 自检框接住拖拽事件，并开 10 秒等待窗口 ([90ca7ac](https://github.com/qsy123-coder/JASM/commit/90ca7aca80efc20162dbf8968876b615a18288a2))
* **settings:** 设置页拖拽自检区块（自检框 + 开始自检/复制结论） ([b0d4ce9](https://github.com/qsy123-coder/JASM/commit/b0d4ce917a060fb5a3305d8490d8c933c5412291))


### Bug Fixes

* **diagnostics:** 启动日志改报「启动时的完整性 + 是否降级」 ([bdf8786](https://github.com/qsy123-coder/JASM/commit/bdf8786ed50f3e4303d6837b65a34e5c60aa1ad8))
* **diagnostics:** 探针节流改成按落点分开 ([2206a5f](https://github.com/qsy123-coder/JASM/commit/2206a5fbc96d783ceaaf710d631d56d371f73c15))
* **diagnostics:** 自检服务的构造函数改回 public —— DI 只认 public 构造函数 ([24787ae](https://github.com/qsy123-coder/JASM/commit/24787aedd9fd79ba962d782e2cbbf9a463c814b6))
* **dragdrop:** DragOver 隔 200ms 重算一次；转发拖拽图像管理器 ([095a015](https://github.com/qsy123-coder/JASM/commit/095a015b856e10540b9c8a9020a65fe360e3ceb2))
* **dragdrop:** 命中测试改用 GetCursorPos 取的坐标，不用 OLE 回调给的 pt ([5d43c55](https://github.com/qsy123-coder/JASM/commit/5d43c55dfe27d610832fb2dfafcc538a510b6fa8))
* **dragdrop:** 收不收不再由坐标决定，坐标只负责"准" ([a3618c5](https://github.com/qsy123-coder/JASM/commit/a3618c557f18879f484a94084e75131a0fa3468a))
* **dragdrop:** 本窗口自己的落点面不再用坐标框边界 ([7d2382a](https://github.com/qsy123-coder/JASM/commit/7d2382ae1e4367fc0144169076bf72a023c422dd))
* **dragdrop:** 浮窗把自己的落点面交给通道兜底 ([f710274](https://github.com/qsy123-coder/JASM/commit/f7102748db1bf9cda10a549badd63c7c28f8075e))
* **dragdrop:** 落下处理递回 UI 线程；浮窗用窗口面兜底 ([8e36b64](https://github.com/qsy123-coder/JASM/commit/8e36b64c60e5c4471a72878a685967ca6d9dd7cd))
* **dragdrop:** 解压后的续体回到 UI 线程，认角色那一步要弹框 ([b417d12](https://github.com/qsy123-coder/JASM/commit/b417d12cafb5431f1fd2850d9a2b9610f3ecc50e))
* **elevation:** 换份拉起来的那一份也量一次级别，别再拿「与 shell 同级」糊过去 ([95edf88](https://github.com/qsy123-coder/JASM/commit/95edf881638caa571a6161ec802e5a961b173493))
* **elevation:** 换份的条件改成「比 shell 高」，而不是「自己是高完整性」 ([9834bd3](https://github.com/qsy123-coder/JASM/commit/9834bd3ece68063505a1b5b24a670d044fa86ad6))
* **i18n:** 提权提示条文案改短，并清掉随弹窗一起删掉的词条 ([8dd9403](https://github.com/qsy123-coder/JASM/commit/8dd9403b0126ff78566833979285c117a18a12cc))
* **mod-drop:** 详情页拖拽被拒时给用户一句话 ([15a5a9d](https://github.com/qsy123-coder/JASM/commit/15a5a9dda2fb124fd9fdf4a2b27cb8b2e131dfc1))
* **mod-drop:** 详情页放行自解压 exe，并给每一条拒绝说出理由 ([499a7c6](https://github.com/qsy123-coder/JASM/commit/499a7c6a63277dc379dba81f80b44cc8bbc02a97))
* **mod-env:** 提权复制失败不再劝用户以管理员身份运行 JASM ([d36a9ee](https://github.com/qsy123-coder/JASM/commit/d36a9ee3d58c3cd52c23ec7a3661ffcc51046d12))
* **mod-env:** 测试启动 740 引导到命令自己的提权开关 ([649fedd](https://github.com/qsy123-coder/JASM/commit/649fedd7c6bbce791c47a96745fae6b27298fd28))
* **mod-pane:** 封面图拖拽被拒时给用户一句话，并改掉劝提权的文案 ([cde3d7a](https://github.com/qsy123-coder/JASM/commit/cde3d7a250485af8dc4b6f2f91e6812b32a6492f))
* **mod-pane:** 封面图落点把「为什么不收」交出来 ([e302757](https://github.com/qsy123-coder/JASM/commit/e302757e67c5e55825381a2a3816c8de8fb76880))
* **overlay:** 刷新失败不再劝用户以管理员身份运行 JASM ([974de23](https://github.com/qsy123-coder/JASM/commit/974de235741b33f060efefc3fe9472cf51c2ed37))
* **overlay:** 向导保存后补一次浮窗初始化 ([a0d80db](https://github.com/qsy123-coder/JASM/commit/a0d80dbbba1c05f9efb9dbb11eecc29f4a1c8806))
* **overlay:** 浮窗初始化改为幂等，可以重复调用 ([e5d8ef7](https://github.com/qsy123-coder/JASM/commit/e5d8ef79401fc761d6f70bb08f0afcca1382f76f))
* **settings:** 自检出结论整段包 try —— 它跑在拖拽回调里，抛异常就是杀进程 ([6348392](https://github.com/qsy123-coder/JASM/commit/6348392c9bd4c8088e5bc29802600d19a90eb7e5))
* **shell:** 反方向那档不再给「做拖拽自检」那个按钮 ([91fe7d9](https://github.com/qsy123-coder/JASM/commit/91fe7d9533af9ccb9c51d9e3250e849db4f822c9))
* **startup:** 删掉提权启动弹窗，信息挪到顶部提示条 ([63377c7](https://github.com/qsy123-coder/JASM/commit/63377c70ca87975e9baf94fd97f002c5852bf849))
* **startup:** 提权提示条改成可关闭 ([5d55556](https://github.com/qsy123-coder/JASM/commit/5d55556e3247efd4fd7f33b91fbcab21cb834896))
* **startup:** 提示条文案取不到时用内联兜底 ([a15d529](https://github.com/qsy123-coder/JASM/commit/a15d529eaa65126caea2121cacfcaaa653900cb1))


### Miscellaneous

* **cswin32:** 列出 GetShellWindow ([c32a214](https://github.com/qsy123-coder/JASM/commit/c32a214b396339acf4081ae6711f9e8746778cb6))
* **cswin32:** 列出 SetTokenInformation 与 GetCurrentProcess ([bd82781](https://github.com/qsy123-coder/JASM/commit/bd8278138d6037bfeffe9ff121d02674f33bc858))
* **cswin32:** 收回 SetTokenInformation 与 GetCurrentProcess ([8035498](https://github.com/qsy123-coder/JASM/commit/80354986132e4b8071be2345e60779c50f2f99e5))
* **diagnostics:** 删掉拖拽自检服务 ([55e6883](https://github.com/qsy123-coder/JASM/commit/55e6883d0ac39acf0d1b53b46aa716481ee2b58c))
* **di:** 不再注册 DragDropSelfCheckService ([5b6a13a](https://github.com/qsy123-coder/JASM/commit/5b6a13adae7a840d58336c069248428113c371cb))
* **di:** 拖放通道注册为单例 ([965a388](https://github.com/qsy123-coder/JASM/commit/965a388e536fb3b143ea4152b6885ba801bc8386))
* **di:** 注册拖拽自检服务 ([4c44e12](https://github.com/qsy123-coder/JASM/commit/4c44e12f67d7f6f7b6889a0eb8afd893184037c0))
* **di:** 落点探针注册为单例 ([ea1b9f5](https://github.com/qsy123-coder/JASM/commit/ea1b9f51654b2961fd368c4ce296a4e60f85ff0b))
* **format:** DragProbe.cs 行尾改回 CRLF 并去掉尾换行 ([c66cb58](https://github.com/qsy123-coder/JASM/commit/c66cb5837aeb41e51c03e806b7444607e8e56447))
* **format:** IntegrityDowngrade.cs 行尾改回 CRLF 并去掉尾换行 ([6852e0f](https://github.com/qsy123-coder/JASM/commit/6852e0ff1b6f5f5a18ea1eb8dd93353785fd7fc6))
* **format:** NativeDropTarget.cs 行尾改回 CRLF 并去掉尾换行 ([66bfa0e](https://github.com/qsy123-coder/JASM/commit/66bfa0e418dc95316d81401d935be551f27c294b))
* **i18n:** 拖拽自检的 zh-cn 词条 ([a7b1ef1](https://github.com/qsy123-coder/JASM/commit/a7b1ef15ac95eeab4c76907d07ab553f564f4259))
* **i18n:** 横幅反方向那档的文案 + 指向自检那句 ([3e66fcd](https://github.com/qsy123-coder/JASM/commit/3e66fcdfac7e08ceff8177c4826957815e95a7ca))
* **i18n:** 清掉自检的词条，并改掉提示条里指向自检的那两句 ([7067828](https://github.com/qsy123-coder/JASM/commit/70678282aa93b9f7cb3dbd46d31ecbb11be01681))
* **i18n:** 自检自身失败时的状态文案 ([46bae17](https://github.com/qsy123-coder/JASM/commit/46bae17ee68c5414d1659cd1d8e1690838a2cd4d))
* **overlay:** 去掉只为自检报告存在的两个属性 ([038de6d](https://github.com/qsy123-coder/JASM/commit/038de6dfe79cf621f8e38b71d594640afd5a7b77))
* **settings:** 删掉拖拽自检的 ViewModel 成员 ([a51865d](https://github.com/qsy123-coder/JASM/commit/a51865da2e4d42a8df4a307f89afb1d0ebad1f5f))
* **settings:** 删掉拖拽自检的页面代码 ([d2babaa](https://github.com/qsy123-coder/JASM/commit/d2babaa6a44a6dc9b5ee4bc38ced8e653c9ee9eb))
* **settings:** 删掉设置页的「拖拽安装排查」整段 ([5e0684e](https://github.com/qsy123-coder/JASM/commit/5e0684efc687bb90ecb499f07d1d37d5182c1d92))


### Documentation

* **diagnostics:** 记下自检服务为何是 internal、且由调用方 App.GetService 取 ([d34283e](https://github.com/qsy123-coder/JASM/commit/d34283eb95e03383d95bca862db58c1d57b886f6))
* **elevation:** 注释跟上自检的删除 ([cde74a0](https://github.com/qsy123-coder/JASM/commit/cde74a0d4c9e60b322487c4f2ff6048e6fee6b8f))
* **package:** README 写明两个包各自的运行时前提 ([3f84af2](https://github.com/qsy123-coder/JASM/commit/3f84af24189c8d741109377a4d6013112041f7a5))
* **shell:** 提示条按钮的注释跟上档位语义 ([bc958fa](https://github.com/qsy123-coder/JASM/commit/bc958fab607628cfc9f8134502462782790dce03))
* 新增拖拽通道兼容改造 PRD（关掉 UAC 的机器） ([51dc854](https://github.com/qsy123-coder/JASM/commit/51dc8544f319fa86abcfd9bb82b3bb05684e0371))
* 新增鸣潮 mod 哈希修复手册 ([675037b](https://github.com/qsy123-coder/JASM/commit/675037b45e6809585157dd53faecc554f2ca8b28))


### Tests

* **diagnostics:** 拖拽自检判定 26 条单测 ([7cab7e4](https://github.com/qsy123-coder/JASM/commit/7cab7e4c9e8efa9ce65c10e98ad417cfd58326a4))
* **elevation:** 交接凭条的格式与时效判定 ([03c6942](https://github.com/qsy123-coder/JASM/commit/03c6942ad469057e48e65b01b6931c4d22f48f86))
* **overlay:** 刷新失败文案改成断言「别再提权 JASM」 ([bc205fb](https://github.com/qsy123-coder/JASM/commit/bc205fb3c107f76f379dcd640d5571b46acced0b))
* 只留完整性级别关系那几条，自检判据的用例删掉 ([2de549e](https://github.com/qsy123-coder/JASM/commit/2de549e1e9aed904b211d8c682691aeb8d67bb55))


### Code Refactoring

* **core:** 自检判据只留 IntegrityRelation 与 Compare ([fd8ae1b](https://github.com/qsy123-coder/JASM/commit/fd8ae1b4c0c1eb8b4b8607a14ba4d4baf345a666))
* **dragdrop:** 探针并入正式通道 ([8a75cf1](https://github.com/qsy123-coder/JASM/commit/8a75cf16c336266e3254afb0b1198ba899293a96))
* **elevation:** 抽出「与 shell 的关系」三档，提示条仍只看「我们更高」 ([684e468](https://github.com/qsy123-coder/JASM/commit/684e4680da1055bb3c65d9e1e6165e5dc27e44a9))

## [2.30.0](https://github.com/qsy123-coder/JASM/compare/v2.29.0...v2.30.0) (2026-09-24)


### Features

* **core:** 新增 InstanceIdentity —— 判另一个同名进程是不是本程序自己的实例 ([9df8ffb](https://github.com/qsy123-coder/JASM/commit/9df8ffb0e6f284d2c29eb319e78ec2847373dd3c))
* **winui:** LifeCycleService 加 FindOtherInstance()，返回同名的那个进程的身份 ([3a80277](https://github.com/qsy123-coder/JASM/commit/3a802772cd186ff277c3effe6130c1ff35fca54d))


### Bug Fixes

* **winui:** 同名但非本程序的 JASM 在跑时弹窗说明并退出，不再把对方窗口拉前台冒充启动成功 ([c07f2a7](https://github.com/qsy123-coder/JASM/commit/c07f2a75879e6bd6e1e4879aabadebae781f2146))


### Miscellaneous

* **winui:** NativeMethods.txt 补 MessageBox（启动时提示另一个 JASM 在跑） ([0ab4f53](https://github.com/qsy123-coder/JASM/commit/0ab4f530e7ff2202437560a224da2e218c9a16e3))


### Tests

* **core:** InstanceIdentity 单测（同路径 / 大小写 / 同名不同目录 / 点段归一 / 读不到路径） ([0a78963](https://github.com/qsy123-coder/JASM/commit/0a78963b559a05b15ed654daf848a291ef1271a1))

## [2.29.0](https://github.com/qsy123-coder/JASM/compare/v2.28.0...v2.29.0) (2026-09-24)


### Features

* **core:** 新增 CursorRecenterGuard，判定光标是不是被游戏挪到了窗口中心 ([ab2fa5f](https://github.com/qsy123-coder/JASM/commit/ab2fa5fde6a707d01bdf97e92e779033758f295f))
* **core:** 新增提权助手「归还前台」命令 4 的协议 ([8466de8](https://github.com/qsy123-coder/JASM/commit/8466de86b4e6ced32e094966c7a83274a5faaf56))
* **core:** 新增送键闸门 RefreshSendPacer（两发 F10 之间至少隔 2.5 秒） ([36507c4](https://github.com/qsy123-coder/JASM/commit/36507c41d52c7c5328d26a8c4bc59d8c3aab0e62))
* **elevator:** 新命令 4 —— 把前台交还给指定窗口 ([b00e12c](https://github.com/qsy123-coder/JASM/commit/b00e12c29bb06bf713d310e0b3b5a852e710d994))
* **input:** ForegroundWindowActivator 支持切前台前先注入一次空输入 ([6f7abec](https://github.com/qsy123-coder/JASM/commit/6f7abec8b14126d15744d087383d98d82b337edd))
* **input:** 合成输入加一次零位移鼠标移动，用于解锁前台锁 ([5644613](https://github.com/qsy123-coder/JASM/commit/5644613dad076c7f36c1f1f29626c3e057d3849b))
* **overlay:** 列表加名字以供滚动 + 选中行高亮 ([13faa89](https://github.com/qsy123-coder/JASM/commit/13faa89c0bab92b21e18d747f8673a1c95542a86))
* **overlay:** 勾选刷新送完键把前台收回浮窗 ([021607f](https://github.com/qsy123-coder/JASM/commit/021607f5e3a28720ef2a1ef14065acc2ec333274))
* **overlay:** 把导航热键接到浮窗的选中 / 切换 / 刷新 ([386d1d5](https://github.com/qsy123-coder/JASM/commit/386d1d52270c76785e48902e6a2aa21b9fc76968))
* **overlay:** 把浮窗句柄交给刷新协调器 ([acaa069](https://github.com/qsy123-coder/JASM/commit/acaa069215cfa2fd2f1aaa70bbda68b9e257267e))
* **overlay:** 探针增加「光标是否压在本进程窗口上」的只读查询 ([77ed3db](https://github.com/qsy123-coder/JASM/commit/77ed3dbecc1eb622cfa3fe62cfd73994b949aa29))
* **overlay:** 注册器扩到唤出键 + 四个导航键（导航键随显隐注册） ([adebfea](https://github.com/qsy123-coder/JASM/commit/adebfead763360cfe44ec30535d19a560e17b1d7))
* **overlay:** 现场补记「点击门槛」—— 看得见点不到是输入归属问题 ([07d8896](https://github.com/qsy123-coder/JASM/commit/07d8896e331a9309782dd8d47f4e2f93e4a95055))
* **overlay:** 行 VM 加 IsSelected，供键盘选中的高亮 ([a00e9f7](https://github.com/qsy123-coder/JASM/commit/a00e9f7c2f01cb4126449964aa4b1307501d9a1f))
* **overlay:** 送键前过闸门，补发不再砸进游戏的重载窗口 ([449f8f5](https://github.com/qsy123-coder/JASM/commit/449f8f5b65e4c46e1d349c3e4091a8847258245c))
* **overlay:** 选中行变化时滚进视野 ([666dd81](https://github.com/qsy123-coder/JASM/commit/666dd81fdaf2a14a833a7596547694b5cbe3c1ad))
* **overlay:** 键盘选中行（上下移动 / 回车切换），过滤后重定位 ([9e39ee6](https://github.com/qsy123-coder/JASM/commit/9e39ee660b0cfe235a99e777ca858c844c7d41b1))
* **winui:** SendKeyAsync 增加「送完键把前台交给谁」参数 ([62f9567](https://github.com/qsy123-coder/JASM/commit/62f9567a1dd067006fd1b82a768ddb115a83235c))
* **winui:** 新增请助手交还前台的调用（命令 4），并按版本门控 ([6a0c25d](https://github.com/qsy123-coder/JASM/commit/6a0c25d568a7053c65d559e6284b620dbbec0da5))
* **winui:** 送完键按调用方要求交还前台（提权支走助手，直发支自己来） ([9787535](https://github.com/qsy123-coder/JASM/commit/9787535c5b29cd58822a145ca911a731362424ae))


### Bug Fixes

* **elevator:** 目标刷新定位窗口时带上 logger，复用候选窗口日志 ([b4494a0](https://github.com/qsy123-coder/JASM/commit/b4494a05b0d6f8f4dd0ee0f3fe46b5dff23393f0))
* **input:** 送键前等用户松开修饰键，别把 F10 发成 Alt+F10 ([39aebf3](https://github.com/qsy123-coder/JASM/commit/39aebf30314f9bee9240833a7653a25e332869c8))
* **keyinput:** 找游戏窗口改挑面积最大的渲染主窗口，并逐条记录候选 ([88e6905](https://github.com/qsy123-coder/JASM/commit/88e6905aa4c78603aa15422f801276d0b4f192de))
* **keyinput:** 提权助手送键补记目标窗口与交办前后台窗口 ([a789e80](https://github.com/qsy123-coder/JASM/commit/a789e80eabbbb8cd96c6e91bd9db120685dc6060))
* **overlay:** 刷新热键给候选，R 被占时退到 Space ([c80b079](https://github.com/qsy123-coder/JASM/commit/c80b0799a560e267d192e8b9beede5e311a7506d))
* **overlay:** 前台被抢走后一秒内拿回来（光标在浮窗上时） ([6931e83](https://github.com/qsy123-coder/JASM/commit/6931e83929c0bd95cbe81e33e53eae999a5dfecd))
* **overlay:** 层级现场改走真 Z 序链，EnumWindows 的枚举位置会漏掉 IME 那一块 ([093be97](https://github.com/qsy123-coder/JASM/commit/093be974d4a5f6d0b99369491b64169deebb0dd2))
* **overlay:** 撤掉无效的置顶重申，订正被实测推翻的注释 ([1677b61](https://github.com/qsy123-coder/JASM/commit/1677b6163eb1fbd51eb6bcf17d3808d9928f5866))
* **overlay:** 置顶自愈改为每秒无条件重申，并定期把层级现场写进日志 ([9fdf9c8](https://github.com/qsy123-coder/JASM/commit/9fdf9c8f7b7396e67f11424c89b454e1329f6588))
* **overlay:** 送键切前台前记下光标，交还前台后若被游戏挪到窗口中心就放回原位 ([d6f049e](https://github.com/qsy123-coder/JASM/commit/d6f049e433db04a4b9e44eae4b8b2fa1bed4748b))


### Miscellaneous

* **elevator:** FileVersion 抬到 4.0.0.0（能力标记：认识归还前台 4） ([ef04c01](https://github.com/qsy123-coder/JASM/commit/ef04c012786ddceb3b85afb435f963a702d60ad4))
* **input:** 注册 GetAsyncKeyState ([09ff37a](https://github.com/qsy123-coder/JASM/commit/09ff37ad69a8880adfdb0c8580685143a9804143))
* **keyinput:** NativeMethods 补 GetClassName（窗口诊断要读类名） ([69e890f](https://github.com/qsy123-coder/JASM/commit/69e890f5463fb616ef8f372810cad5936e5c5a4a))
* **overlay:** 新增浮窗层级现场探针，用于区分置顶带被压与被合成器绕开 ([2022789](https://github.com/qsy123-coder/JASM/commit/202278932bd25543d09b9bf011a344e9422762b9))
* **overlay:** 注册 GetTopWindow / GetWindow，供真 Z 序链遍历 ([09b996b](https://github.com/qsy123-coder/JASM/commit/09b996be6de3dfe41167c94bfe645e81dfec218b))
* **overlay:** 注册 WindowFromPoint / GetGUIThreadInfo / GetClipCursor ([09f2c3a](https://github.com/qsy123-coder/JASM/commit/09f2c3a4f214c381a14fa5cdd303f2e3404901c1))
* **winui:** NativeMethods.txt 补 SetCursorPos ([e314279](https://github.com/qsy123-coder/JASM/commit/e3142790b52b257d981a3bd73dd3f3eb0048950a))


### Documentation

* **overlay:** 把单选刷新那行的注释改成代码的实际行为 ([0e2c2db](https://github.com/qsy123-coder/JASM/commit/0e2c2db27f5dc1a8a4545dc54edfc66175ce6c4d))
* **overlay:** 探针里那句「多半是完整性级别挡的」猜错了原因 ([fd2760b](https://github.com/qsy123-coder/JASM/commit/fd2760b6c0baae490cb44e0cdb26708236180d7b))
* **overlay:** 订正「前台=我」的读法，实测它会自发出现 ([846323e](https://github.com/qsy123-coder/JASM/commit/846323e6a8895f13dc98b45ba1d91d0a1e661019))
* 第 10 节补助手命令 4（归还前台）与 4.0.0.0 版本门控 ([f9604a7](https://github.com/qsy123-coder/JASM/commit/f9604a74f2128da71c16524d0ffd9d16bf95213b))


### Tests

* **core:** CursorRecenterGuard 单测（没动不还原 / 贴着中心才还原 / 用户自己挪走一律放过） ([ab0fe20](https://github.com/qsy123-coder/JASM/commit/ab0fe20ff9b86a7211446eab44a65f604c66eddc))
* **core:** RefreshSendPacer 单测（首发送键不等待 / 等满阈值 / 边界 / 补发被推后） ([6735179](https://github.com/qsy123-coder/JASM/commit/67351796b5a78acc5771a2c4ca5e2ef3b166ca71))
* **core:** 补归还前台命令 4 的协议测试 ([6fd7279](https://github.com/qsy123-coder/JASM/commit/6fd72791da31f0ca2e35fcdae89fadfd9aff26a0))


### Code Refactoring

* **core:** 窗口句柄行的编解码抽成一份，并加「前台没交还」原因 token ([53e08b2](https://github.com/qsy123-coder/JASM/commit/53e08b2cbdef12547e9ea385b526b931681f87c3))

## [2.28.0](https://github.com/qsy123-coder/JASM/compare/v2.27.1...v2.28.0) (2026-09-24)


### Features

* **build:** 单文件模式也构建助手，产物缺失即失败 ([4ff38c5](https://github.com/qsy123-coder/JASM/commit/4ff38c56cf20bc1f91145e502e8230696e9326b3))
* **core:** 新增 d3dx.ini 定位与目标进程名解析，供提权刷新链路共用 ([d44f5dd](https://github.com/qsy123-coder/JASM/commit/d44f5dd06fad97e807675e7b08fbb25477ff77bb))
* **core:** 新增提权刷新协议：带目标窗口的命令与版本能力判别 ([32c0bec](https://github.com/qsy123-coder/JASM/commit/32c0bec8f6e74ecee5159012b777242e93370dc5))
* **elevator:** ElevatorService 支持请助手代发按键 ([aead020](https://github.com/qsy123-coder/JASM/commit/aead02089e561b7dad1d365b81c23099330517cc))
* **elevator:** 助手路径改用内嵌副本解析，去掉「换 folder 版」的错建议 ([8ee3eea](https://github.com/qsy123-coder/JASM/commit/8ee3eea2158d162029e7018a884ac770dbcd95ca))
* **elevator:** 实现送键命令 3（提权助手代发按键） ([f1d221d](https://github.com/qsy123-coder/JASM/commit/f1d221d6512fde974f15fb1002fd68bb337098a2))
* **elevator:** 把提权助手内嵌进主 exe ([65fb209](https://github.com/qsy123-coder/JASM/commit/65fb209234bb39b1775d29f28d25471355a74d80))
* **elevator:** 新增助手释放与候选选择的纯决策 helper ([031e1c5](https://github.com/qsy123-coder/JASM/commit/031e1c59b6d3d85b167798d8181970a18b1d7256))
* **elevator:** 新增带目标窗口的刷新命令 2，抢不到前台就拒发 F10 并回执原因 ([792cc0b](https://github.com/qsy123-coder/JASM/commit/792cc0b3e88e52e050f5ee7cf569806baca0bf57))
* **elevator:** 新增把内嵌助手释放到 LOCALAPPDATA 的执行体 ([640e136](https://github.com/qsy123-coder/JASM/commit/640e136e0c820632bc248afc6be2f895bbe27611))
* **elevator:** 新增送键命令协议（Elevator 管道命令 3） ([3be4eb4](https://github.com/qsy123-coder/JASM/commit/3be4eb4ebe7dbea6b76d6005a38560767ba2219a))
* **elevator:** 标记 FileVersion 2.0.0.0 作为「认识 2 命令」的能力标记 ([62f7d4c](https://github.com/qsy123-coder/JASM/commit/62f7d4cd7111f4971d4b4cc264339b3109d1433a))
* **elevator:** 注册 ElevatorProvisioner 单例 ([e1e856b](https://github.com/qsy123-coder/JASM/commit/e1e856bb3e42980f12cfc0a1c9cd7abc827aa394))
* **elevator:** 能力标记抬到 3.0.0.0 并链入按键协议源文件 ([9798835](https://github.com/qsy123-coder/JASM/commit/9798835d7f270c7bc06eac6c074179e4579cf496))
* **i18n:** 补浮窗标题与搜索框占位文案（en-us） ([cb65f68](https://github.com/qsy123-coder/JASM/commit/cb65f68e3a147b13193426dad67cd59ea1f2014f))
* **i18n:** 补浮窗标题与搜索框占位文案（es-ar） ([9077fad](https://github.com/qsy123-coder/JASM/commit/9077fad96989bcdf59cefb5be6e014e036d2d96b))
* **i18n:** 补浮窗标题与搜索框占位文案（ru-ru） ([51c130b](https://github.com/qsy123-coder/JASM/commit/51c130bf632b28aae66a566387be7498eef8aa74))
* **i18n:** 补浮窗标题与搜索框占位文案（zh-cn） ([a56973f](https://github.com/qsy123-coder/JASM/commit/a56973fc476fdc3ffcc4fda0289e820e37732ca4))
* **keybinding:** KeySwap 面板增加段名中文显示属性 ([d1ed1f5](https://github.com/qsy123-coder/JASM/commit/d1ed1f50318f72b8de195d85b88ebbd99a3f2add))
* **keybinding:** KeySwap 面板段名改绑中文显示 ([97909a0](https://github.com/qsy123-coder/JASM/commit/97909a08373fc498a4c7d9935d23546d457a3996))
* **keybinding:** NativeMethods 补充完整性级别探测所需 Win32 API ([2f89d1e](https://github.com/qsy123-coder/JASM/commit/2f89d1eba98581cadb72ff08a9fb7ed31cd4aa45))
* **keybinding:** 加按键徽章点击发送处理器 ([ec82b53](https://github.com/qsy123-coder/JASM/commit/ec82b53107348e50a9c5f3ba0a00c60d3e0fd169))
* **keybinding:** 发送前比对进程完整性级别，注定被 UIPI 丢掉时前置拒绝 ([36b4b46](https://github.com/qsy123-coder/JASM/commit/36b4b46e4bbd417945e5d30e1b2e7887e9b0baa6))
* **keybinding:** 声明 SendInput / EnumWindows 等 Win32 API ([8226bd4](https://github.com/qsy123-coder/JASM/commit/8226bd40ed3c407a11aae3bbf2dfb82b7868e28d))
* **keybinding:** 实现定位游戏窗口并合成按键发送 ([dbda091](https://github.com/qsy123-coder/JASM/commit/dbda091b5191795b745bebb8e63d0a483e85f60f))
* **keybinding:** 按键徽章改为可点击按钮 ([9039aaf](https://github.com/qsy123-coder/JASM/commit/9039aafa62c8a2872fc28db4c7fc24cbf73e3e06))
* **keybinding:** 按键映射标签输出中文 ([eabba7f](https://github.com/qsy123-coder/JASM/commit/eabba7f8bac8064dcde5809f480eb14dfb63deed))
* **keybinding:** 新增 d3dx.ini target 解析 ([1c6100c](https://github.com/qsy123-coder/JASM/commit/1c6100c61f30ca5d431f5d6b8da3accaeea083b0))
* **keybinding:** 新增 IGameKeySender 接口与发送状态 ([9498e61](https://github.com/qsy123-coder/JASM/commit/9498e6115d7ace99235f5b9a3bf3016fc355f864))
* **keybinding:** 新增 NeedsElevation 状态，区分 UIPI 拦截与 SendInput 被拒 ([8ab73ea](https://github.com/qsy123-coder/JASM/commit/8ab73eaaf30b0f6f4547df1a32a18dca966f101c))
* **keybinding:** 新增唯一的 SendInput 实现，主程序与助手共用 ([af1c875](https://github.com/qsy123-coder/JASM/commit/af1c8751c5b4048ac0c37fe8a15f57451e5112a2))
* **keybinding:** 新增按键名→显示+VK码词表 ([7df2382](https://github.com/qsy123-coder/JASM/commit/7df23823a9d619292df56eaf367f7de304b23fa5))
* **keybinding:** 新增按键标签汉化词表与本地化器 ([4054beb](https://github.com/qsy123-coder/JASM/commit/4054beb01668117a7426e156636136d754706cc6))
* **keybinding:** 新增提权助手的行协议，载荷全为数字以防注入 ([c77ca30](https://github.com/qsy123-coder/JASM/commit/c77ca3083f9b10578bfe4bf5cfd844015b008666))
* **keybinding:** 新增窗口/进程只读查询，供提权助手校验目标窗口 ([f96a699](https://github.com/qsy123-coder/JASM/commit/f96a699f868e8e571e3baf68a58d3bd1a8f63ec3))
* **keybinding:** 解析出 VK 码与修饰键并带到 UI 模型 ([3c1838b](https://github.com/qsy123-coder/JASM/commit/3c1838b02e9e96ac943745824e622ffa9c5845fa))
* **keybinding:** 需提权状态给出「以管理员身份重开 JASM」的中文提示 ([7db6ea0](https://github.com/qsy123-coder/JASM/commit/7db6ea077319b27227d3d7d1240a98d2157d9995))
* **localize:** 按键映射段名补 250+ 词条，实测 247 个真实段名的完整汉化率 144→212 ([89959c0](https://github.com/qsy123-coder/JASM/commit/89959c06d6638277981807c87b2337a3071aa218))
* **market:** ModMarketMod 实现 IMarketModRow ([85f1e54](https://github.com/qsy123-coder/JASM/commit/85f1e544b308e29c2083ef169c68bc1e0520ae17))
* **market:** 复刻 PostgREST ilike 的 LIKE 模式匹配 ([97fc745](https://github.com/qsy123-coder/JASM/commit/97fc74529806e781c701f7748cc21960fd42dcd0))
* **market:** 失败态可见化并加降级横幅 ([1935cd8](https://github.com/qsy123-coder/JASM/commit/1935cd861a29379389cbbae4f0a4d6785fb9fa78))
* **market:** 市场查询失败时降级到 COS 快照 ([e671f5c](https://github.com/qsy123-coder/JASM/commit/e671f5c341bac4309c7f319ea1c4777e7b87a2be))
* **market:** 抽出共用的 JSON 反序列化选项 ([2fa8b3c](https://github.com/qsy123-coder/JASM/commit/2fa8b3cc2c9d51adc31012848624990b4aaa18cf))
* **market:** 新增 IMarketModRow 最小行视图接口 ([b0d5697](https://github.com/qsy123-coder/JASM/commit/b0d5697e1e8b8bf260a466f78963c31918fbf12a))
* **market:** 新增 MarketQuery 查询模型与分页结果 ([6b977c3](https://github.com/qsy123-coder/JASM/commit/6b977c3fcfcee97bf08cdd806eb321dfe0027508))
* **market:** 新增分类计数唯一收敛点 MarketCategoryTally ([6d532f3](https://github.com/qsy123-coder/JASM/commit/6d532f36e5aea7dbc4bd95113f7dbb4a341463a5))
* **market:** 新增快照下载/解压/缓存服务 ([fafaa11](https://github.com/qsy123-coder/JASM/commit/fafaa111f5e38c097300ba6d38938c869ea8f048))
* **market:** 新增快照载体,持有 JsonDocument 不释放 ([4b4c206](https://github.com/qsy123-coder/JASM/commit/4b4c2060fe8d0d3a89950174f1afe441193df395))
* **market:** 新增本地筛选/排序/分页引擎 ([df71e2e](https://github.com/qsy123-coder/JASM/commit/df71e2e2da8ca4ae64fe68e4ccb14a360f505a5b))
* **market:** 空状态文案绑定与重试按钮 ([cc303c6](https://github.com/qsy123-coder/JASM/commit/cc303c6dea1e420a0e6f873b2126626790b55197))
* **market:** 结果模型增加降级标记与错误信息 ([39fede6](https://github.com/qsy123-coder/JASM/commit/39fede69e12c485527c4550cbe840ab5dce3ddc8))
* **market:** 配置项新增快照地址 SnapshotUrl ([ed295fd](https://github.com/qsy123-coder/JASM/commit/ed295fd15abd87432c8bb54ca4c960f3fdab19e1))
* **overlay:** Mod 行加上勾选命令与失败回滚 ([22caa3d](https://github.com/qsy123-coder/JASM/commit/22caa3d65bfe3d93d2f85fbbcbe48263540d2729))
* **overlay:** NativeMethods 补浮窗热键与扩展样式读写所需 API ([7575372](https://github.com/qsy123-coder/JASM/commit/7575372e901353d40f88b0112b34a3ab3004629a))
* **overlay:** 刷新协调器给出状态行用的成功/失败标志 ([1055c9c](https://github.com/qsy123-coder/JASM/commit/1055c9c29b8ab8d5a0ad554850700d1f00c77b0b))
* **overlay:** 协调器暴露 CanRequestRefresh 供刷新按钮置灰 ([0e3014a](https://github.com/qsy123-coder/JASM/commit/0e3014a438c53994ec9e22b293810cc88e850eeb))
* **overlay:** 启动时拉起浮窗（当前仅鸣潮） ([9275098](https://github.com/qsy123-coder/JASM/commit/927509850ce51d1db0eaca79f7297a5739f69f4d))
* **overlay:** 新增刷新合并状态机 ([66adafa](https://github.com/qsy123-coder/JASM/commit/66adafa51c73f9be04752e8732f9211b68923264))
* **overlay:** 新增浮窗 Mod 列表的过滤与排序 ([b506f4a](https://github.com/qsy123-coder/JASM/commit/b506f4a4c5a16de449fdbfe110e4b1ea92e33790))
* **overlay:** 新增浮窗 Mod 行模型（字段映射对齐主窗口画廊） ([a87ff49](https://github.com/qsy123-coder/JASM/commit/a87ff49e065ec6ad64ca9f1525826d4aad689abc))
* **overlay:** 新增浮窗 ViewModel（角色/搜索/勾选即刷新/双向同步） ([4168036](https://github.com/qsy123-coder/JASM/commit/416803689f56a866eb7aeaac176daf21cdd9f1fa))
* **overlay:** 新增浮窗位置解析（居中 + 夹回工作区） ([515a8ab](https://github.com/qsy123-coder/JASM/commit/515a8abfb767c088aba502822098dc2f62801437))
* **overlay:** 新增浮窗候选热键表与挑选规则 ([21d570d](https://github.com/qsy123-coder/JASM/commit/21d570d11d5b708f928d19efdd5a1defb3166ad7))
* **overlay:** 新增浮窗全局热键注册服务 ([4f70bd9](https://github.com/qsy123-coder/JASM/commit/4f70bd9998da6d6111e66eb8a6b7ad2aa07e010d))
* **overlay:** 新增浮窗刷新协调器（合并 + 结局上报） ([542a186](https://github.com/qsy123-coder/JASM/commit/542a186fd37bf70a76e037e2d231e9bc7eba5dce))
* **overlay:** 新增浮窗刷新结局的分类与文案 ([56f00d3](https://github.com/qsy123-coder/JASM/commit/56f00d3a394ecc80bc17ce47f6300518058f56db))
* **overlay:** 新增浮窗宿主服务（建窗口 + 全局热键 + 按热键切显隐） ([92c2433](https://github.com/qsy123-coder/JASM/commit/92c24332692eac2b918bed24e325404f8bee4cfb))
* **overlay:** 新增浮窗界面（角色选择/搜索/状态行/勾选列表 + 拖动条） ([3c16de9](https://github.com/qsy123-coder/JASM/commit/3c16de9ca8b66e997df8c1fdfd578156d1cc7c47))
* **overlay:** 新增浮窗窗口本体（无边框置顶不夺焦点 + 拖动/位置记忆） ([a7fc404](https://github.com/qsy123-coder/JASM/commit/a7fc4045f82356b37761da198014a51b35d2f475))
* **overlay:** 新增浮窗设置（窗口座标 + 上次选中角色） ([fc78fcb](https://github.com/qsy123-coder/JASM/commit/fc78fcb3913a171720dd5ce10bcf89cca3b414dd))
* **overlay:** 注册浮窗刷新协调器与宿主服务 ([0ff2ac6](https://github.com/qsy123-coder/JASM/commit/0ff2ac644ca01f709b3af8c3d858a3cc54378ecb))
* **overlay:** 浮窗 ViewModel 暴露列表是否为空，供空态提示控制显隐 ([3a2458a](https://github.com/qsy123-coder/JASM/commit/3a2458a704d678b62e173fad3bbff3d2da076c4e))
* **overlay:** 浮窗刷新结局补「助手版本过旧」 ([e2cf30b](https://github.com/qsy123-coder/JASM/commit/e2cf30beab12c0150c8f2d5cb3c306c2048d1bb8))
* **overlay:** 浮窗支持单选/多选模式，单选独占并自动刷新 ([8a0238d](https://github.com/qsy123-coder/JASM/commit/8a0238dad66f6ec64ce20a3d8ba8a574b8a150c9))
* **overlay:** 浮窗新增模式选择与手动刷新按钮 ([f3d844f](https://github.com/qsy123-coder/JASM/commit/f3d844f9b487e45f671f89db308233e04199db27))
* **overlay:** 移植浮窗扩展样式读写服务 ([c8f7169](https://github.com/qsy123-coder/JASM/commit/c8f7169d8778ce7d94a8bf89565e8588bcbfa93b))
* **overlay:** 补充单选/多选/刷新的中文文案 ([4a064ca](https://github.com/qsy123-coder/JASM/commit/4a064ca856b53a20194994b9b2d32145e0815f35))
* **overlay:** 补充单选/多选/刷新的俄语文案 ([40c5113](https://github.com/qsy123-coder/JASM/commit/40c5113f0b3e1e5759a5d947b66db305c148a006))
* **overlay:** 补充单选/多选/刷新的英文文案 ([157e978](https://github.com/qsy123-coder/JASM/commit/157e978892831a67a8a3ccb8c2a99449feadbc1d))
* **overlay:** 补充单选/多选/刷新的西语文案 ([486cb48](https://github.com/qsy123-coder/JASM/commit/486cb485a4082e8fa715755dc0c78d1d163be4ed))
* **overlay:** 角色下拉显示头像（DisplayMemberPath 换成 ItemTemplate） ([b564678](https://github.com/qsy123-coder/JASM/commit/b5646786d08478111ed8d6c20748a1670d94ca13))
* **overlay:** 角色下拉行改为「角色 + 头像」的显示包装 ([263857b](https://github.com/qsy123-coder/JASM/commit/263857bed76818c48cf94c88532e64944ff8d588))
* **overlay:** 角色列表改用带头像的 OverlayCharacterItem ([b8a87de](https://github.com/qsy123-coder/JASM/commit/b8a87de7e3a7f94c448930aa2d1f46039a1b2794))
* **overlay:** 设置新增 MultiSelectMode 开关(默认单选) ([8332675](https://github.com/qsy123-coder/JASM/commit/8332675b6a18b4647d217a8f8071286584b37c92))
* **spike:** 原型启动逻辑，未处理异常一律落盘 ([2da40fb](https://github.com/qsy123-coder/JASM/commit/2da40fbb363cc6df33b5f04310cee1628cb5ed40))
* **spike:** 新增全局热键注册，候选键列表自动挑第一个可用的 ([fc4f82a](https://github.com/qsy123-coder/JASM/commit/fc4f82a13909b0a910ac5c08c58330ac3fe82850))
* **spike:** 新增原型 App 入口 XAML ([724de5e](https://github.com/qsy123-coder/JASM/commit/724de5e4c1c85605dd2dcefadbaa9838935ae22c))
* **spike:** 新增原型窗口逻辑，含置顶自愈、点击计数、热键显隐、拖动 ([4729214](https://github.com/qsy123-coder/JASM/commit/4729214c5029f0888d145947f7ee70232a04ef16))
* **spike:** 新增扩展样式读写层，NOACTIVATE/TOPMOST 一律以回读为准 ([82bf9ff](https://github.com/qsy123-coder/JASM/commit/82bf9ff7ab8890e7a4a348611e3c87ee0d677d12))
* **spike:** 新增落盘日志 SpikeLog，窗口自己消失时留下证据 ([deb2b71](https://github.com/qsy123-coder/JASM/commit/deb2b7137ea05a170a9b219b80921510d0b99880))
* **spike:** 新增诊断面板 XAML，按钮配色不依赖主题笔刷 ([439ba40](https://github.com/qsy123-coder/JASM/commit/439ba403ede65e13c74ece3c282aaa3cb796a547))
* **spike:** 新增鸣潮游戏内浮窗 Phase 0 原型工程，刻意不进 sln ([db5555c](https://github.com/qsy123-coder/JASM/commit/db5555c4598cb1126e677e3d1ba7e0727e2ab4d9))
* **winui:** 刷新按 Elevator 版本分流，带目标窗口并处理回执 ([50de71c](https://github.com/qsy123-coder/JASM/commit/50de71cf5527d682e6e6f699f007fc8b2bddd2ca))


### Bug Fixes

* **build:** 打包前清掉 output/ 与同名旧压缩包 ([dee9981](https://github.com/qsy123-coder/JASM/commit/dee998120e0a27d5b56b980ab23de528415cede9))
* **build:** 提交单文件发布配置 FolderProfileSingleFile.pubxml（CI 缺它只能产出空壳 exe） ([b3f4a75](https://github.com/qsy123-coder/JASM/commit/b3f4a75b6fb0cc3581ef5b1fafb326b7e85296da))
* F10 提权刷新同样先由 JASM 同步切前台 ([0a4418f](https://github.com/qsy123-coder/JASM/commit/0a4418fa2aaadf1770793d81e4e85c4378fcf0c8))
* **ini:** GetIniValue 只按首个等号切分，不再把值里的 = 吞掉 ([14062d8](https://github.com/qsy123-coder/JASM/commit/14062d8bf71d93c4ca41b06fd357910c8f3b50a4))
* **keybinding:** 按键名裸写(. / Home / PgUp)解析不到键码，徽章灰掉点不了 ([1249feb](https://github.com/qsy123-coder/JASM/commit/1249feb2473826264e59b6f814bffbdf9826cc7b))
* **keyinput:** NeedsElevation 兜底文案不再劝用户换 folder 版 ([abc6dd0](https://github.com/qsy123-coder/JASM/commit/abc6dd0900f99f9acf6a6788cfaebe74467edb93))
* **keyinput:** 游戏提权时改由提权助手代发按键，不再让用户重启 JASM ([a46a2aa](https://github.com/qsy123-coder/JASM/commit/a46a2aae2d95b816d45933045e77469261ff4ffd))
* **keyinput:** 送键失败文案区分「助手不可用」与「助手拒发」 ([6b6d88a](https://github.com/qsy123-coder/JASM/commit/6b6d88a54da2090745091c4d3ce50eb457e3dfcb))
* not-foreground 文案不再建议「先点一下游戏画面再试」 ([ab1bb36](https://github.com/qsy123-coder/JASM/commit/ab1bb368b294a5860e3ba51431e7c65a42edc1d8))
* **overlay:** 勾选即刷新改走按键徽章的送键通道，修复游戏内勾选不重载 ([d57ed6e](https://github.com/qsy123-coder/JASM/commit/d57ed6e1447bb9339aa2dfead63093c36a546b16))
* **overlay:** 建窗口前先切回 UI 线程（线程池上 new Window 会以 stowed exception 打挂进程） ([a3e1026](https://github.com/qsy123-coder/JASM/commit/a3e102649a93d3adfb49978ccab442acd47d4102))
* **overlay:** 手动初始化页面级 x:Bind（本窗口永不激活，生成的 Activated 钩子从不触发） ([681adb2](https://github.com/qsy123-coder/JASM/commit/681adb2d48dc30466b93ecf89a787ca1190ad66e))
* **overlay:** 改为首次显示时摆位并确认置顶（浮窗从不 Activate，Activated 事件不会来） ([367290c](https://github.com/qsy123-coder/JASM/commit/367290c131506218e1cb237ae81d5006303decf5))
* **overlay:** 浮窗文字看不清（钉死 Dark 主题 + 提高对比）与状态文案被右边缘切掉 ([b72c527](https://github.com/qsy123-coder/JASM/commit/b72c5275eaa9640fef95cd709aee0506166da038))
* 新增 ForegroundWindowActivator 统一「还原并切前台」 ([5e13e3e](https://github.com/qsy123-coder/JASM/commit/5e13e3e36c5d77c945ca1aec62f7ce59a29e55d4))
* 送键前由 JASM 在同步段切前台，不再指望提权助手抢 ([e42fe87](https://github.com/qsy123-coder/JASM/commit/e42fe87128bb9c6306da8838a405cadc286a0a71))


### Performance Improvements

* **overlay:** 拖动改用「按下时光标 + 窗口位置」算绝对坐标 ([718fa5d](https://github.com/qsy123-coder/JASM/commit/718fa5d371c7cb1249a21eaef4345a33c976a2b0))


### Miscellaneous

* .gitignore 忽略本地构建/发布产物与截图，消除 IDE 的 897 项改动噪音 ([ab71ac1](https://github.com/qsy123-coder/JASM/commit/ab71ac17e35ad1b91b7474fa9ae8231661f3cfb0))
* **config:** appsettings 补上 COS 快照地址 ([50739b5](https://github.com/qsy123-coder/JASM/commit/50739b54d18ecd5d54c2c68a860df2cb5e0973d8))
* **di:** 注册 IGameKeySender ([91f50bb](https://github.com/qsy123-coder/JASM/commit/91f50bb1c392e80ba7e200b3bb2db88b4bd6cce1))
* **di:** 注册独立的快照 HttpClient 与服务 ([1a553e4](https://github.com/qsy123-coder/JASM/commit/1a553e4b5cfd76e29a1ecd45d581b7576291ac7b))
* **elevator:** 刷新回执超时的日志文案同步去掉「完整包」 ([a695bfc](https://github.com/qsy123-coder/JASM/commit/a695bfc01d23b56772a53405baf021738e59eb62))
* **gitignore:** 反忽略 Properties/PublishProfiles/*.pubxml，发布配置必须进版本库 ([1ae8890](https://github.com/qsy123-coder/JASM/commit/1ae8890f2b02eec6ac726a3936025c3f71fdb420))
* **keybinding:** CsWin32 清单补 QueryFullProcessImageName ([a30f531](https://github.com/qsy123-coder/JASM/commit/a30f53103bb31b5661528c5868e12dddc52453ae))
* NativeMethods.txt 补 AllowSetForegroundWindow（切前台授权） ([e34a06f](https://github.com/qsy123-coder/JASM/commit/e34a06fc63bd601f34c6228fe4832a7faf00006a))
* **overlay:** NativeMethods 补 GetCursorPos / GetWindowRect（拖动要读光标与窗口真实位置） ([aa343ef](https://github.com/qsy123-coder/JASM/commit/aa343ef5c2f8feeb634bbad7ef901d71e9143a22))
* **spike:** CsWin32 源生成清单，声明原型用到的 win32 函数 ([5dee2ea](https://github.com/qsy123-coder/JASM/commit/5dee2ea65e9a3007315f830320efed306253a5c5))
* **spike:** 清单声明 asInvoker —— 要验的正是非提权进程能否盖在提权游戏上 ([6772aaa](https://github.com/qsy123-coder/JASM/commit/6772aaad76ac8045dc16116f1857d7eed40edec5))


### Documentation

* **overlay:** 归档鸣潮浮窗 Phase 1 实机验收结果，标注 §17.4 阻塞项已解 ([0fd895b](https://github.com/qsy123-coder/JASM/commit/0fd895bf40a76bead65366f005c8a97662801bd1))
* README 订正「勾选 Mod 会自动刷新」与助手指令的过期描述 ([19af929](https://github.com/qsy123-coder/JASM/commit/19af9292c346a7fea4c3fbb0285d560ebe240cb3))
* **spike:** 记录 Phase 0 的四个问题、三个坑与 Go 判定 ([9fbb24d](https://github.com/qsy123-coder/JASM/commit/9fbb24d2c460571805555b3b9ae61e8281c8d88f))
* 修正发布链路里已过期的描述，补「助手内嵌」与单文件 workflow ([1d34461](https://github.com/qsy123-coder/JASM/commit/1d3446146c3a4e77c62b068f4076c3eede7834b6))
* 新增第 17 节，归档游戏内浮窗 Phase 0 实测基线 ([99670cc](https://github.com/qsy123-coder/JASM/commit/99670ccdcda175bf405929e23a50ff865c6ecdf9))
* 新增鸣潮游戏内浮窗切换 Mod 的 PRD ([f873bdd](https://github.com/qsy123-coder/JASM/commit/f873bddfa4d9f6a5fd13a255d11ab8f724e96304))


### Continuous Integration

* folder 包改为构建并打包 Elevator.exe，修好助手发不出去的链路 ([b950fd5](https://github.com/qsy123-coder/JASM/commit/b950fd580d5fdfa956cf7baafa52d6b6305c6840))
* 单文件包的 workflow 补上 MSVC 探测 ([4811115](https://github.com/qsy123-coder/JASM/commit/4811115710470cb2662e86ed0d9f1881a5dd673e))
* 新增单文件包构建 workflow ([3516c11](https://github.com/qsy123-coder/JASM/commit/3516c11020414f5ac5b716c5e1c76035522bdcfa))
* 绕开 ILCompiler 过期的 VS 版本探测，修好 AOT 助手构建 ([7af2664](https://github.com/qsy123-coder/JASM/commit/7af2664fb7b90f4a31645480a1b3b06eb742553d))
* 自包含包同样构建并打包 Elevator.exe ([416fe4d](https://github.com/qsy123-coder/JASM/commit/416fe4df0425e8baf2972d91d5c9f98bd361e5e9))
* 自包含包同样绕开 ILCompiler 过期的 VS 版本探测 ([993bc73](https://github.com/qsy123-coder/JASM/commit/993bc735baa1f5990a17ce84214967ca54b4aba8))


### Tests

* **core:** 覆盖 d3dx.ini 候选顺序、空路径守卫与目标解析 ([18dbadf](https://github.com/qsy123-coder/JASM/commit/18dbadfccd00f04cc094321887722813527360bb))
* **core:** 覆盖刷新命令字面量、版本门与回执解析 ([e331d73](https://github.com/qsy123-coder/JASM/commit/e331d73754656a0722681dca812777ee05d4ca11))
* **elevator:** 覆盖助手释放门与候选选择的边界 ([a104312](https://github.com/qsy123-coder/JASM/commit/a1043125e8c00e37844207be89c03dbaf3bbff5c))
* **elevator:** 覆盖送键协议的命令字、版本门与载荷往返 ([20a11fe](https://github.com/qsy123-coder/JASM/commit/20a11feeef675eb3c2fd97b2deb80d3b413fbd7b))
* **keybinding:** 补充按键标签汉化单元测试 ([4a505c3](https://github.com/qsy123-coder/JASM/commit/4a505c340df35a3ee5197a8873224dcafc62a75a))
* **keybinding:** 覆盖 d3dx.ini target 解析 ([0ba433a](https://github.com/qsy123-coder/JASM/commit/0ba433a18aa364c9ce1edaf24c05c21a438bc977))
* **keybinding:** 覆盖护栏的修饰键白名单、重复修饰键与危险组合 ([9d613ba](https://github.com/qsy123-coder/JASM/commit/9d613ba92cbab2bcd25885c094893cba06a02275))
* **keybinding:** 覆盖按键可发送判定 ([c470683](https://github.com/qsy123-coder/JASM/commit/c470683742c3cc7ffb04d55d1d14e6e219fb6e38))
* **keybinding:** 覆盖按键名显示与 VK 码映射 ([b137822](https://github.com/qsy123-coder/JASM/commit/b13782275648ef31cc9ea7f22d05e08330d6b065))
* **keybinding:** 覆盖行协议的编解码与各类非法载荷 ([017ee6a](https://github.com/qsy123-coder/JASM/commit/017ee6a96c88c9ed7a0f047ee0b77f47466feaf7))
* **keybinding:** 覆盖裸显示名别名与补齐的 F13-24 / 小键盘运算符 / 锁定键 ([e4133e6](https://github.com/qsy123-coder/JASM/commit/e4133e616edb4f438275c035e30be3e1067be548))
* **keybinding:** 覆盖裸符号键、含等号的 = 键、鼠标键不可发送 ([3b401ea](https://github.com/qsy123-coder/JASM/commit/3b401eabea1482b996a23ca92381203b9b7ec743))
* **localize:** 钉住实测段落名的汉化结果，含刻意不翻的不透明作者 ID ([93ac7a5](https://github.com/qsy123-coder/JASM/commit/93ac7a551e4b0c12b0a33c09bf36a8a487bc6cf2))
* **market:** JsonElement 适配器作为 IMarketModRow 测试实现 ([d072f45](https://github.com/qsy123-coder/JASM/commit/d072f459fd061605c550b17ccd30c9c7c3f24190))
* **market:** 快照 fixture 随构建产物落盘 ([6da25b0](https://github.com/qsy123-coder/JASM/commit/6da25b0f7c10d3f0fe59b253de6332c2336f8fc1))
* **market:** 新增快照 fixture(边界样本) ([3cd840c](https://github.com/qsy123-coder/JASM/commit/3cd840cea6cbaeeeeac45e24090a8ce74c5d5e83))
* **market:** 覆盖 ilike 通配符语义 ([74f9b51](https://github.com/qsy123-coder/JASM/commit/74f9b516e3329dcca883746399b11de9ed1d058d))
* **market:** 覆盖分类计数算术与两路一致性 ([a276362](https://github.com/qsy123-coder/JASM/commit/a2763625b8bdfec48cbdc897cf54ca4b89c9444d))
* **market:** 覆盖快照解压与容错反序列化 ([617d72f](https://github.com/qsy123-coder/JASM/commit/617d72f5567717d7f65b6cf7bfec15ce6f800e52))
* **market:** 覆盖查询引擎筛选/排序/分页 ([b13e576](https://github.com/qsy123-coder/JASM/commit/b13e5766087167f36c60541646df64a727c78c56))
* **overlay:** 刷新结局文案用例改跟新词表 ([e956436](https://github.com/qsy123-coder/JASM/commit/e9564369dc5b586ac3c6d3669241437ed73d2c0a))
* **overlay:** 覆盖「助手版本过旧」的文案方向 ([025ee02](https://github.com/qsy123-coder/JASM/commit/025ee02e91b4ed57721fe10fbbe5eaf243b1dc55))
* **overlay:** 覆盖候选热键的挑选、回退与失败文案 ([e74c550](https://github.com/qsy123-coder/JASM/commit/e74c55005f36d50043abc7646f732daf9431572a))
* **overlay:** 覆盖刷新合并的补发与在跑状态 ([821b9c8](https://github.com/qsy123-coder/JASM/commit/821b9c8e883c6180e0e8ef9f0d3595ea02185cb7))
* **overlay:** 覆盖刷新结局的归类与文案 ([17bbfd7](https://github.com/qsy123-coder/JASM/commit/17bbfd7544d7532302c72d29fe26d255b4515451))
* **overlay:** 覆盖浮窗位置的居中、夹取与负坐标 ([099e708](https://github.com/qsy123-coder/JASM/commit/099e7085dc3cfb0011cc0967cbaa950f6432f3a6))
* **overlay:** 覆盖浮窗过滤的匹配字段与已启用前移 ([8d1d652](https://github.com/qsy123-coder/JASM/commit/8d1d652695cd1ba1e3468985bcf897475cf16364))


### Code Refactoring

* **elevator:** 删掉已被送键通道取代的浮窗刷新方法 ([17971c3](https://github.com/qsy123-coder/JASM/commit/17971c30ef46914488459c7bbd461c8c650115c2))
* **elevator:** 带目标的刷新把回执返回给调用方，并新增浮窗刷新入口 ([dfecffc](https://github.com/qsy123-coder/JASM/commit/dfecffc39f0e5bfb77ae40a36f02e8e82789698a))
* **keybinding:** 把危险组合键护栏抽到 Core，主程序与提权助手共用同一份实现 ([05c2745](https://github.com/qsy123-coder/JASM/commit/05c2745ae00181affd20d3d7347019f086567f37))
* **keybinding:** 改用 Core 的 KeyChordGuard，不再自带一份护栏 ([17be2f6](https://github.com/qsy123-coder/JASM/commit/17be2f6b6baaecbcff0566fb8a7656d85b984bed))
* **keyinput:** 送键结果带上动态失败原因 ([6bed648](https://github.com/qsy123-coder/JASM/commit/6bed648c8d44c2611de19ee82cb3162eed47dd31))
* **overlay:** 刷新结局词表改跟送键通道，删掉助手回执那一套 ([b9750a0](https://github.com/qsy123-coder/JASM/commit/b9750a0b6ca4ba2c52ad006a5d1d3844512bd0e8))
* **winui:** GameKeySender 复用 D3dxIniTargetResolver 与 WindowProcessQuery ([832cda4](https://github.com/qsy123-coder/JASM/commit/832cda40808d921544f090d02f8ae651deb721e4))
* **winui:** GetProcessIds/FindGameWindow 移入 WindowProcessQuery，行尾规整为 CRLF ([bed7b5c](https://github.com/qsy123-coder/JASM/commit/bed7b5cd415a65bde1141fe5e15e7c73314e9d05))

## [2.27.1](https://github.com/qsy123-coder/JASM/compare/v2.27.0...v2.27.1) (2026-09-14)


### Bug Fixes

* **logging:** 日志路径改为绝对路径，不再依赖进程工作目录 ([7744636](https://github.com/qsy123-coder/JASM/commit/774463616ec1cc0bf628d98ef5e690b8e8abfcf8))
* **update:** 自更新重启时带上工作目录，避免日志落到临时目录 ([99a18e8](https://github.com/qsy123-coder/JASM/commit/99a18e844b4d0174da3ca4f3481c0284b693b508))

## [2.27.0](https://github.com/qsy123-coder/JASM/compare/v2.26.1...v2.27.0) (2026-09-14)


### Reverts

* **startup:** 撤掉启动页的 XXMI 目录选择器 ([d3300f3](https://github.com/qsy123-coder/JASM/commit/d3300f368d81aa3bae891d45be06a72f6691767a))
* **startup:** 撤掉启动页的 XXMI 路径行，改放到向导「安装位置」行 ([47ee6db](https://github.com/qsy123-coder/JASM/commit/47ee6db428bb60abaa32271cef2683458939269c))


### Features

* **build:** 新增 XXMI 多版本包打包脚本 PackXxmiVersions.py ([693711c](https://github.com/qsy123-coder/JASM/commit/693711cd2a3e3f62c07e95929eb64f7cb55cf211))
* **modenv:** DI 注册版本目录服务与备份服务 ([13da6c9](https://github.com/qsy123-coder/JASM/commit/13da6c90b10d9d9c11c21cc92039ee7fbbdb7f94))
* **modenv:** Facade 接入版本选择、版本回退与备份还原 ([81a0088](https://github.com/qsy123-coder/JASM/commit/81a0088654b2ddbd694115219e17b2cf44b92d94))
* **modenv:** InstallPackageAsync 支持镜像目标目录 ([c01c6bb](https://github.com/qsy123-coder/JASM/commit/c01c6bb05f9fbb0f100f755feb5972dc0abb7277))
* **modenv:** ModEnvSetupOptions 增加 VersionCatalogUrl 与 KeepBackupCount ([b38c93d](https://github.com/qsy123-coder/JASM/commit/b38c93d97b34afe18815efb95aff536f87891a00))
* **modenv:** 一键配置支持调用方指定 XXMI 根目录 ([c7c23dd](https://github.com/qsy123-coder/JASM/commit/c7c23dd2ad112f76829e5119cbfab1a700a003a8))
* **modenv:** 向导「安装位置」行右侧加「更改…」「用默认」 ([90aadeb](https://github.com/qsy123-coder/JASM/commit/90aadebece231024df6764cdfac5ad5b6c5fa7b6))
* **modenv:** 向导内选择 XXMI 安装目录并即时重跑预检 ([a80c6fd](https://github.com/qsy123-coder/JASM/commit/a80c6fd782615734898e590bb33ef56fcb192722))
* **modenv:** 向导接受调用方传入的 XXMI 根目录 ([f30a23b](https://github.com/qsy123-coder/JASM/commit/f30a23b5f2e8ace1f827795c8aacd61c612c5dae))
* **modenv:** 向导暴露 HasCustomRootFolder 供「用默认」按钮显隐 ([c69e02e](https://github.com/qsy123-coder/JASM/commit/c69e02edf510de3ac8816c932efd992d47f49b21))
* **modenv:** 对话框接线恢复备份按钮 ([06e5fbd](https://github.com/qsy123-coder/JASM/commit/06e5fbd377b37b26c3730d56221f45b100b11e4c))
* **modenv:** 抑制启动器缓存的过期版本提示 ([2f466f6](https://github.com/qsy123-coder/JASM/commit/2f466f6eed387acd91561511d48dd916eae079ff))
* **modenv:** 新增可选版本目录模型 ModEnvVersionCatalog ([df33c96](https://github.com/qsy123-coder/JASM/commit/df33c96228aa83f12f1d2faf5e47641432774d8f))
* **modenv:** 新增版本号比较工具 ModEnvVersion ([11954ed](https://github.com/qsy123-coder/JASM/commit/11954edfe47a884a8948773ce571eaf1ee163d80))
* **modenv:** 新增版本备份服务 ModEnvBackupService ([764e5be](https://github.com/qsy123-coder/JASM/commit/764e5be23e94793670d9745ee52a5fdc0ca3c409))
* **modenv:** 新增版本目录服务 ModEnvVersionCatalogService ([e077a29](https://github.com/qsy123-coder/JASM/commit/e077a29f6b04cf5045dfd7808317a4dfcfc46b86))
* **modenv:** 配置向导 ViewModel 增加版本选择与备份还原 ([12dbcac](https://github.com/qsy123-coder/JASM/commit/12dbcac0123204b3fabdb657c9627e7885ad2b5e))
* **modenv:** 配置对话框增加 XXMI 版本下拉框与备份恢复区 ([0a2ba2c](https://github.com/qsy123-coder/JASM/commit/0a2ba2cf39b26fc88a8bb72f21a0be3a8efc6e2a))
* **options:** 新增 XxmiRootFolderPath 保存 XXMI 安装位置 ([a295e13](https://github.com/qsy123-coder/JASM/commit/a295e13f012f5f33897c8f0167880f8d9723e770))
* **settings:** 一键配置复用启动页选定的 XXMI 根目录 ([1c3fd36](https://github.com/qsy123-coder/JASM/commit/1c3fd36f17f221eb0bffa08557d4c608b966595d))
* **startup:** 启动页支持自选 XXMI 安装位置 ([badf3ca](https://github.com/qsy123-coder/JASM/commit/badf3ca3f93cc9e15bb661d124a9cff28a14751d))
* **startup:** 启动页新增 XXMI 安装位置一行 ([d05dffd](https://github.com/qsy123-coder/JASM/commit/d05dffd89d7411f9ebc89b539a21fd8b2fafddfb))
* **startup:** 新增 XXMI 安装目录选择器 ([508dfcf](https://github.com/qsy123-coder/JASM/commit/508dfcfacf30bd622d446cce06adbb9bc1b3683a))


### Bug Fixes

* **build:** XXMI 版本包白名单纳入 Manifest.json ([28929c6](https://github.com/qsy123-coder/JASM/commit/28929c6606b614d86f369fde3a6bf516d31df589))
* **modenv:** XXMI 基础包同时写入 Resources\Packages\XXMI ([7061016](https://github.com/qsy123-coder/JASM/commit/706101646ba272349a4a98a1a238b61380795e33))
* **modenv:** 向导按钮行固定底部，选完版本无需下滑 ([a1eed11](https://github.com/qsy123-coder/JASM/commit/a1eed1185187a873ac1b5b0b7c4e81ad4704698a))
* **modenv:** 改用对齐启动器缓存版本的方式消除「更新」误报 ([128f1f3](https://github.com/qsy123-coder/JASM/commit/128f1f34d9eac975696110f4cebc7cca46cf6b41))
* **modenv:** 版本下拉默认选中当前已安装版本 ([b5dc9b7](https://github.com/qsy123-coder/JASM/commit/b5dc9b75b57d4e91f44d7ae4ea377b061e6fdbe7))
* **settings:** 向导改过的 XXMI 安装位置立即落盘 ([b186f0b](https://github.com/qsy123-coder/JASM/commit/b186f0beaff0d4ba37bdd75277fde578b13c5cf8))
* **startup:** 向导关闭后立即落盘 XXMI 安装位置 ([138c5ae](https://github.com/qsy123-coder/JASM/commit/138c5ae1a2f2961f54122f983bb549d5ba1f23b7))


### Miscellaneous

* **modenv:** appsettings 填入 VersionCatalogUrl 与 KeepBackupCount ([a12e52a](https://github.com/qsy123-coder/JASM/commit/a12e52aa2dad54c8ffee56723146da94979f58ce))


### Documentation

* **cdn:** 补充 xxmi-versions.json 的生成与上传说明 ([53f6b2e](https://github.com/qsy123-coder/JASM/commit/53f6b2ef31892684a95a0023a3427d6dfe03e356))
* **mod-env-hand-test:** §14.2 兼容性矩阵补实测结果（四版本 Mod 均正常） ([b31b7c5](https://github.com/qsy123-coder/JASM/commit/b31b7c593de1086bee8a1a5ecfeac4c4f80a0d11))
* **mod-env-hand-test:** §14.3 改为「默认选中已装版本」，补重跑/恢复用例 ([3c127f9](https://github.com/qsy123-coder/JASM/commit/3c127f92322ea6df4584dc9a66d434e75d3413a2))
* **mod-env-hand-test:** §15 改为「缓存对齐到实装版本」并记录 skipped_version 不生效的实测 ([17ec046](https://github.com/qsy123-coder/JASM/commit/17ec04657559b23286f832be0e2e2c1da07f2a49))
* **mod-env-hand-test:** §16 改为向导「安装位置」行，补取消/落盘用例 ([d3b8974](https://github.com/qsy123-coder/JASM/commit/d3b89741d81eb87b78e87b3c6e4bec303d00fca4))
* **mod-env-hand-test:** 补充 §16 启动页自选 XXMI 安装位置 ([84fb8cd](https://github.com/qsy123-coder/JASM/commit/84fb8cdf1b5d275a0cc796e18e0cdea261516c1c))
* **mod-env-hand-test:** 补充启动器更新误报抑制的验收项 ([43650c3](https://github.com/qsy123-coder/JASM/commit/43650c31d461038a5e1a5219288b3322c95c1d03))
* **mod-env:** 手测清单覆盖两处框架副本与启动器版本校验 ([8d828a2](https://github.com/qsy123-coder/JASM/commit/8d828a2d97a67b03f5e4a677f2ee1c99d8167f69))
* **mod-env:** 说明 Manifest.json 分发要求与两份清单哈希须一致 ([b8edc2e](https://github.com/qsy123-coder/JASM/commit/b8edc2ee455a2c337649d254055eef29ff47b760))
* **test:** 补 XXMI 版本选择与回退手测清单（第 14 节） ([75f62b3](https://github.com/qsy123-coder/JASM/commit/75f62b376ec68b32a08e4a5e52a27236e9fbb3ce))
* 新增 XXMI 版本选择与回退 PRD ([af7e82d](https://github.com/qsy123-coder/JASM/commit/af7e82da8eb28a51781f7391932881a931bd3129))


### Code Refactoring

* **modenv:** CopyToTargetAsync 由 private 放宽为 internal ([0ae7950](https://github.com/qsy123-coder/JASM/commit/0ae795048a1abcb6fe118188087a0aa15905212d))

## [2.26.0](https://github.com/qsy123-coder/JASM/compare/v2.25.0...v2.26.0) (2026-09-08)


### Features

* **market:** 卡片占位改纯色 + 加载动画 + 图片源离屏折叠 ([4d15cdb](https://github.com/qsy123-coder/JASM/commit/4d15cdb2de6be91a8998a0da7fa86b179accb7e6))
* **market:** 点开详情按 id 补拉 description,并丢弃过期异步结果 ([cbe339e](https://github.com/qsy123-coder/JASM/commit/cbe339e3139a0540c2a4afec83ac5f2c9c7f9493))
* **market:** 视口懒加载图片源,滚到才设 Source 减少并发 COS 拉图 ([df09867](https://github.com/qsy123-coder/JASM/commit/df09867a99e5bee6e975936242683a72609e845c))
* **market:** 详情描述 TextBlock 命名,作为补拉 description 的回填目标 ([1834f7a](https://github.com/qsy123-coder/JASM/commit/1834f7a54dfc39c4c52d8f26493c58d9f2222ab5))


### Bug Fixes

* **update:** AutoUpdater 下载源与回退链接改指 fork 仓库 ([bd567e3](https://github.com/qsy123-coder/JASM/commit/bd567e3fc9367aeb236bbbe12f28431daa15a306))
* **update:** UpdateChecker 更新检测改指 fork 仓库 ([f9ccc3d](https://github.com/qsy123-coder/JASM/commit/f9ccc3de84dfa113b2e4c7d90c78447020ebb0e9))


### Performance Improvements

* **market:** ModMarketService 列表用窄字段投影 + 分类计数短TTL缓存 ([6a70c65](https://github.com/qsy123-coder/JASM/commit/6a70c65d8baed484800d0a87158216d9aa54c3e3))


### Miscellaneous

* **gitignore:** 忽略 Release.py 构建输出目录 output/ ([39528f0](https://github.com/qsy123-coder/JASM/commit/39528f019bd7317e7f745ea8fc781e6faa9d2664))
* **release:** bump version 2.25.0 -&gt; 2.26.0 ([50f7ec8](https://github.com/qsy123-coder/JASM/commit/50f7ec87c162432fd1d586dd0dfb2dbd4e96d32e))


### Continuous Integration

* **release:** release-please 监听 master 以匹配默认分支 ([c26c525](https://github.com/qsy123-coder/JASM/commit/c26c525a6641d2387df8eebc62f1c9d80aaf3627))

## [2.25.0](https://github.com/qsy123-coder/JASM/compare/v2.24.0...v2.25.0) (2026-09-06)


### Fixes

* 游戏数据同步不再覆盖 `game.json` 与 `.dataversion`,修复了「一键配置 Mod 环境」按钮在 2.24.0 消失的问题(由 2.24.0 之前打包的旧数据包在同步时覆盖了内置的 game.json 导致)
* 游戏数据打包脚本不再把 `game.json` 与 `.dataversion` 打进数据包,从源头杜绝数据包覆盖静态配置

## [2.24.0](https://github.com/qsy123-coder/JASM/compare/v2.23.0...v2.24.0) (2026-08-29)


### Features

* Downloads are now resilient on weak networks: automatic retry with exponential backoff (max 3 attempts), resumable downloads from `.part` files, a 30s stall timeout that auto-resumes, throttled progress with speed display, and stale `.part` cleanup
* One-click Mod environment setup keeps already-installed packages when a later package fails: an incremental `.modenv.json` marker is written after each package
* The setup wizard now shows a "Test Launch" button after a successful configuration to launch the game with mods in one click
* Added the Denia (达妮娅) character to the Wuthering Waves character list

## [2.23.0](https://github.com/qsy123-coder/JASM/compare/v2.22.9...v2.23.0) (2026-08-29)


### Features

* One-click Mod environment setup for Wuthering Waves: auto-detects the game install, downloads & installs the XXMI injector, WWMi game package and the XXMI Launcher (GUI) from a China-friendly CDN, with resumable downloads, SHA256 verification and idempotent repair/update
* One-click setup auto-fills the importer/mods paths and the launcher's game folder, creates a desktop shortcut, and fixes the launcher's UTF-8 BOM "load config failed" dialog
* One-click setup now auto-configures the game start commands: "Start Game" launches the game with mods via `XXMI Launcher.exe --xxmi WWMI --nogui`, and "Start 3Dmigoto" opens the launcher GUI

## [2.22.9](https://github.com/Jorixon/JASM/compare/v2.22.8...v2.22.9) (2026-01-18)


### Miscellaneous

* Added characters for Genshin, HSR, WuWa and ZZZ ([#408](https://github.com/Jorixon/JASM/issues/408)) ([ae293bc](https://github.com/Jorixon/JASM/commit/ae293bce2f3c2a1a2c0db2535c48324cf4ea3bc3))

## [2.22.8](https://github.com/Jorixon/JASM/compare/v2.22.7...v2.22.8) (2025-11-15)


### Miscellaneous

* Added missing skins and characters for Genshin, HSR, ZZZ and WuWa ([#399](https://github.com/Jorixon/JASM/issues/399)) ([8af5af9](https://github.com/Jorixon/JASM/commit/8af5af9653752cfc95d2a15310615f59fdc9e482))

## [2.22.7](https://github.com/Jorixon/JASM/compare/v2.22.6...v2.22.7) (2025-07-01)


### Miscellaneous

* Added character skins for WuWa and added new characters for WuWa and Honkai Star Rail ([#393](https://github.com/Jorixon/JASM/issues/393)) ([cb34add](https://github.com/Jorixon/JASM/commit/cb34addbfbf021e1c8f6fd6c5401cb6a2cae8cf1))

## [2.22.6](https://github.com/Jorixon/JASM/compare/v2.22.5...v2.22.6) (2025-06-16)


### Miscellaneous

* Added ZZZ Characters and Genshin Characters ([#388](https://github.com/Jorixon/JASM/issues/388)) ([a2b806f](https://github.com/Jorixon/JASM/commit/a2b806fba902394e6e9cf3bb72fdb148adc198e6))

## [2.22.5](https://github.com/Jorixon/JASM/compare/v2.22.4...v2.22.5) (2025-05-25)


### Bug Fixes

* Window size is now saved and restored correctly when using DPI scaling ([#384](https://github.com/Jorixon/JASM/issues/384)) ([160b156](https://github.com/Jorixon/JASM/commit/160b1566a44671e103fb7f755553c4348efecf7e))


### Miscellaneous

* Added Hugo, Missing WuWa skins, Current and upcoming patch Star Rail and WuWa characters ([#383](https://github.com/Jorixon/JASM/issues/383)) ([df20a59](https://github.com/Jorixon/JASM/commit/df20a59630f0441bf6f246d72713af5ac3e03673))
* Updated release dates for Star Rail, WuWa and ZZZ characters ([9ed4f58](https://github.com/Jorixon/JASM/commit/9ed4f587cf7670a463efac5c151e55f04bf5596a))

## [2.22.4](https://github.com/Jorixon/JASM/compare/v2.22.3...v2.22.4) (2025-05-13)


### Miscellaneous

* Updated RU locale for Genshin, ZZZ and HSR ([#378](https://github.com/Jorixon/JASM/issues/378)) ([d332d98](https://github.com/Jorixon/JASM/commit/d332d98b56e9336c269f193d886a044112aeaf45))

## [2.22.3](https://github.com/Jorixon/JASM/compare/v2.22.2...v2.22.3) (2025-05-11)


### Miscellaneous

* Added Vivian, Escoffier and missing Genshin skins ([#377](https://github.com/Jorixon/JASM/issues/377)) ([8735754](https://github.com/Jorixon/JASM/commit/87357544eade0a7ef6767692cd1af313576ae0b8))

## [2.22.2](https://github.com/Jorixon/JASM/compare/v2.22.1...v2.22.2) (2025-04-20)


### Bug Fixes

* JASM crashing on startup if there is a custom character with same internal name as another moddableObject (npc,weapon,etc) ([254ab3a](https://github.com/Jorixon/JASM/commit/254ab3af585ff2f1828a03694e378794026b63e6))

## [2.22.1](https://github.com/Jorixon/JASM/compare/v2.22.0...v2.22.1) (2025-04-20)


### Miscellaneous

* Updated WinAppSDK to 1.7.1 ([#370](https://github.com/Jorixon/JASM/issues/370)) ([1143fc3](https://github.com/Jorixon/JASM/commit/1143fc354212d1c58504a114bfffeea2520783eb))
* **Genshin:** Updated images and release dates for Iansan and Varesa ([#370](https://github.com/Jorixon/JASM/issues/370)) ([1143fc3](https://github.com/Jorixon/JASM/commit/1143fc354212d1c58504a114bfffeea2520783eb))

## [2.22.0](https://github.com/Jorixon/JASM/compare/v2.21.1...v2.22.0) (2025-03-09)


### Features

* **gallery:** Support paste image and save at the gallery page ([#349](https://github.com/Jorixon/JASM/issues/349)) ([776275b](https://github.com/Jorixon/JASM/commit/776275bf7376e5ccb5365f8f3f7915d36f1fb04c))


### Bug Fixes

* Pinned characters not being moved to the top on character overview page ([#355](https://github.com/Jorixon/JASM/issues/355)) ([0388d59](https://github.com/Jorixon/JASM/commit/0388d5965a4069586ce2f8fb2a1c0e624089f54d))


### Miscellaneous

* **Genshin:** Added Iansan and Varesa ([#352](https://github.com/Jorixon/JASM/issues/352)) ([97a7389](https://github.com/Jorixon/JASM/commit/97a738993836888bd1fd6e0aefb6ba0590662869))
* **Honkai:** Added Castorice and Anaxa ([#352](https://github.com/Jorixon/JASM/issues/352)) ([97a7389](https://github.com/Jorixon/JASM/commit/97a738993836888bd1fd6e0aefb6ba0590662869))
* **WuWa:** Added Cantarella ([#352](https://github.com/Jorixon/JASM/issues/352)) ([97a7389](https://github.com/Jorixon/JASM/commit/97a738993836888bd1fd6e0aefb6ba0590662869))

## [2.21.1](https://github.com/Jorixon/JASM/compare/v2.21.0...v2.21.1) (2025-02-16)


### Miscellaneous

* **Genshin:** Added Mizuki ([#339](https://github.com/Jorixon/JASM/issues/339)) ([75926b2](https://github.com/Jorixon/JASM/commit/75926b2b3c4da211f833037c2da96bfd420b3718))
* **Honkai:** Added March Nascent Spring skin, Mem and Garmentmaker ([#339](https://github.com/Jorixon/JASM/issues/339)) ([75926b2](https://github.com/Jorixon/JASM/commit/75926b2b3c4da211f833037c2da96bfd420b3718))
* **ZZZ:** Added Pulchra, SS Anby and Trigger ([#339](https://github.com/Jorixon/JASM/issues/339)) ([75926b2](https://github.com/Jorixon/JASM/commit/75926b2b3c4da211f833037c2da96bfd420b3718))
* Updated winAppSdk to 1.6.5 ([#345](https://github.com/Jorixon/JASM/issues/345)) ([efcdcec](https://github.com/Jorixon/JASM/commit/efcdceccf7f5af75c0017217ef5523bc18121a11))

## [2.21.0](https://github.com/Jorixon/JASM/compare/v2.20.0...v2.21.0) (2025-01-19)


### Features

* **preset:** Support randomizing mods at characters page ([#331](https://github.com/Jorixon/JASM/issues/331)) ([7932b96](https://github.com/Jorixon/JASM/commit/7932b96e2c02038f278a768861ded13711af5dd7))


### Bug Fixes

* Occasional issue where some mods were not added when creating preset ([#333](https://github.com/Jorixon/JASM/issues/333)) ([a9edda0](https://github.com/Jorixon/JASM/commit/a9edda013703d5d9a40203d6f62f81a5bc4ffab9))


### Miscellaneous

* Updated WinAppSDK to 1.6.4 and project packages ([#333](https://github.com/Jorixon/JASM/issues/333)) ([a9edda0](https://github.com/Jorixon/JASM/commit/a9edda013703d5d9a40203d6f62f81a5bc4ffab9))

## [2.20.0](https://github.com/Jorixon/JASM/compare/v2.19.0...v2.20.0) (2025-01-12)


### Features

* Added two new context items to the character overview right click menu. "Disable all mods" and "Open Folder..." ([#327](https://github.com/Jorixon/JASM/issues/327)) ([ed89b08](https://github.com/Jorixon/JASM/commit/ed89b0899377d8cf5516b460fe16df5d98312834))


### Bug Fixes

* When navigating back from the character details page to the character overview, it will now correctly scroll the character into view ([#327](https://github.com/Jorixon/JASM/issues/327)) ([ed89b08](https://github.com/Jorixon/JASM/commit/ed89b0899377d8cf5516b460fe16df5d98312834))


### Miscellaneous

* Added a button to open the cached download folder that JASM uses on the settings page ([#327](https://github.com/Jorixon/JASM/issues/327)) ([ed89b08](https://github.com/Jorixon/JASM/commit/ed89b0899377d8cf5516b460fe16df5d98312834))
* **Genshin:** Updated some existing character's images ([#327](https://github.com/Jorixon/JASM/issues/327)) ([ed89b08](https://github.com/Jorixon/JASM/commit/ed89b0899377d8cf5516b460fe16df5d98312834))
* Removed old legacy character details page ([#327](https://github.com/Jorixon/JASM/issues/327)) ([ed89b08](https://github.com/Jorixon/JASM/commit/ed89b0899377d8cf5516b460fe16df5d98312834))

## [2.19.0](https://github.com/Jorixon/JASM/compare/v2.18.8...v2.19.0) (2025-01-11)


### Features

* Add support for creating custom characters within JASM on the Character management page ([#315](https://github.com/Jorixon/JASM/issues/315)) ([24a9429](https://github.com/Jorixon/JASM/commit/24a9429bb478fccb5233264626f7588745f6a21b))


### Miscellaneous

* Minor performance optimizations ([24a9429](https://github.com/Jorixon/JASM/commit/24a9429bb478fccb5233264626f7588745f6a21b))
* When selecting the .ini file for a mod in the mod pane, the mod's folder path will be copied to clipboard ([24a9429](https://github.com/Jorixon/JASM/commit/24a9429bb478fccb5233264626f7588745f6a21b))


### Code Refactoring

* Changed naming scheme of Genshin image files ([24a9429](https://github.com/Jorixon/JASM/commit/24a9429bb478fccb5233264626f7588745f6a21b))

## [2.18.8](https://github.com/Jorixon/JASM/compare/v2.18.7...v2.18.8) (2025-01-09)


### Miscellaneous

* Added Mydei and various WuWa characters ([#319](https://github.com/Jorixon/JASM/issues/319)) ([8548692](https://github.com/Jorixon/JASM/commit/8548692e815c15e8dc8e7ca623e81713ced7988b))

## [2.18.7](https://github.com/Jorixon/JASM/compare/v2.18.6...v2.18.7) (2024-12-30)


### Miscellaneous

* **Honkai:** Added character Tribbie ([#317](https://github.com/Jorixon/JASM/issues/317)) ([66acb47](https://github.com/Jorixon/JASM/commit/66acb4741f53396002606f2cd569cc1672d9a54c))

## [2.18.6](https://github.com/Jorixon/JASM/compare/v2.18.5...v2.18.6) (2024-12-21)


### Bug Fixes

* Unable to set mod preview image by pasting a file image ([#313](https://github.com/Jorixon/JASM/issues/313)) ([572ab0c](https://github.com/Jorixon/JASM/commit/572ab0cff77e40ece137c16919396384caca1d02))

## [2.18.5](https://github.com/Jorixon/JASM/compare/v2.18.4...v2.18.5) (2024-12-21)


### Miscellaneous

* **zzz:** Added lighter and updated release dates of some characters ([#311](https://github.com/Jorixon/JASM/issues/311)) ([82b20ae](https://github.com/Jorixon/JASM/commit/82b20aeb31e2e9392816919f5741f2bebd64b682))

## [2.18.4](https://github.com/Jorixon/JASM/compare/v2.18.3...v2.18.4) (2024-12-17)


### Miscellaneous

* **Genshin:** Updated character Citlali Info and added characters Mavuika and Lan Yan ([#307](https://github.com/Jorixon/JASM/issues/307)) ([3f40d5b](https://github.com/Jorixon/JASM/commit/3f40d5bfbdb7a37eb829063a30180877c4552b5a))
* **Honkai:** Added character Aglaea ([#307](https://github.com/Jorixon/JASM/issues/307)) ([3f40d5b](https://github.com/Jorixon/JASM/commit/3f40d5bfbdb7a37eb829063a30180877c4552b5a))
* **WuWa:** Added character Lumi ([#307](https://github.com/Jorixon/JASM/issues/307)) ([3f40d5b](https://github.com/Jorixon/JASM/commit/3f40d5bfbdb7a37eb829063a30180877c4552b5a))
* **ZZZ:** Added characters Harumasa, Astra and Evelyn ([#307](https://github.com/Jorixon/JASM/issues/307)) ([3f40d5b](https://github.com/Jorixon/JASM/commit/3f40d5bfbdb7a37eb829063a30180877c4552b5a))

## [2.18.3](https://github.com/Jorixon/JASM/compare/v2.18.2...v2.18.3) (2024-11-23)


### Miscellaneous

* Added 'The Herta' ([#298](https://github.com/Jorixon/JASM/issues/298)) ([0e27b0a](https://github.com/Jorixon/JASM/commit/0e27b0a67dbaa349e6b9e727d427f329744ef146))
* Updated WinAppSdk to 1.6.3 ([#300](https://github.com/Jorixon/JASM/issues/300)) ([b93d6ce](https://github.com/Jorixon/JASM/commit/b93d6ce3f6f36cc2ea8a4576b3bc7602b7ecd294))

## [2.18.2](https://github.com/Jorixon/JASM/compare/v2.18.1...v2.18.2) (2024-11-18)


### Miscellaneous

* **Honkai:** Added Rappa ([#296](https://github.com/Jorixon/JASM/issues/296)) ([6a9de77](https://github.com/Jorixon/JASM/commit/6a9de778eb6ebdabf79d9a244e827672f63fc981))
* Updated to .NET 9 ([b247e30](https://github.com/Jorixon/JASM/commit/b247e30c3efd66abd6529833f2ed0e76106562d1))

## [2.18.1](https://github.com/Jorixon/JASM/compare/v2.18.0...v2.18.1) (2024-11-15)


### Miscellaneous

* Add Camellya, Fugue, and Sunday ([#292](https://github.com/Jorixon/JASM/issues/292)) ([b75ad63](https://github.com/Jorixon/JASM/commit/b75ad6334a12b180f22ec92ca54b3a46c2bdb471))

## [2.18.0](https://github.com/Jorixon/JASM/compare/v2.17.1...v2.18.0) (2024-11-10)


### Features

* Added disable all mods button on settings page ([5c617df](https://github.com/Jorixon/JASM/commit/5c617df0885c7d69ca07c7bc35110c9374196b8f))
* Added disable all mods for character button to character details page ([#287](https://github.com/Jorixon/JASM/issues/287)) ([5c617df](https://github.com/Jorixon/JASM/commit/5c617df0885c7d69ca07c7bc35110c9374196b8f))
* Added filter option to only show characters with at least one enabled mod ([5c617df](https://github.com/Jorixon/JASM/commit/5c617df0885c7d69ca07c7bc35110c9374196b8f))
* Show number of mods enabled on the character card and show colored underline if any mods are enabled ([5c617df](https://github.com/Jorixon/JASM/commit/5c617df0885c7d69ca07c7bc35110c9374196b8f))


### Bug Fixes

* Potential fix for drag and drop not working for WinRAR ([#288](https://github.com/Jorixon/JASM/issues/288)) ([45026dc](https://github.com/Jorixon/JASM/commit/45026dc1934f051d2217f8f4d892123ecbf061fe))


### Miscellaneous

* Updated ui text for description field on the mod installer window ([ddbc628](https://github.com/Jorixon/JASM/commit/ddbc6283f4b34eaba3cf1647b3b122864ddd83fe))

## [2.17.1](https://github.com/Jorixon/JASM/compare/v2.17.0...v2.17.1) (2024-11-08)


### Miscellaneous

* **ZZZ:** Add Yanagi ([#282](https://github.com/Jorixon/JASM/issues/282)) ([626f507](https://github.com/Jorixon/JASM/commit/626f507ca2b630b2fc2042620ce9dfd11935e279))

## [2.17.0](https://github.com/Jorixon/JASM/compare/v2.16.3...v2.17.0) (2024-11-04)


### Features

* Rewrite code for CharacterDetailsPage ([#262](https://github.com/Jorixon/JASM/issues/262)) ([1bb8a6c](https://github.com/Jorixon/JASM/commit/1bb8a6cd2d7d1d9756b1252319e28b3f029c9aaa))


### Bug Fixes

* Don't remove mod notification if closing window while loading mod info ([1bb8a6c](https://github.com/Jorixon/JASM/commit/1bb8a6cd2d7d1d9756b1252319e28b3f029c9aaa))

## [2.16.3](https://github.com/Jorixon/JASM/compare/v2.16.2...v2.16.3) (2024-10-11)


### Miscellaneous

* Fix name for Ororon ([#273](https://github.com/Jorixon/JASM/issues/273)) ([baab6b5](https://github.com/Jorixon/JASM/commit/baab6b55c04a72738c5753a31feb6013db064b52))

## [2.16.2](https://github.com/Jorixon/JASM/compare/v2.16.1...v2.16.2) (2024-10-11)


### Miscellaneous

* Add Genshin 5.1 and 5.2 characters ([#270](https://github.com/Jorixon/JASM/issues/270)) ([3eb44b4](https://github.com/Jorixon/JASM/commit/3eb44b418ad32db7708ce274ffda9a0b16001299))
* Updated packages and winappsdk ([#271](https://github.com/Jorixon/JASM/issues/271)) ([4a22f2d](https://github.com/Jorixon/JASM/commit/4a22f2d4778593f91a5686f173b49cefe21694fb))

## [2.16.1](https://github.com/Jorixon/JASM/compare/v2.16.0...v2.16.1) (2024-10-05)


### Miscellaneous

* **WuWa:** Added Shorekeeper and Youhu ([#267](https://github.com/Jorixon/JASM/issues/267)) ([d7854e1](https://github.com/Jorixon/JASM/commit/d7854e19c0c395de026a91598c3ee8c3b98b7fca))

## [2.16.0](https://github.com/Jorixon/JASM/compare/v2.15.0...v2.16.0) (2024-09-21)


### Features

* Allow for automatically replacing an existing mod in a preset with a new mod when installing new mods ([#258](https://github.com/Jorixon/JASM/issues/258)) ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))
* For the CharacterDetailsPage grid ordering is persisted in memory ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))
* Now possible to filter to only characters where there is a mod notification i.e. Mod update / new mod added. New filter dropdown added to the left of the Element icons. ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))
* Now possible to start JASM and switch to specific game trough command line args. See FAQ for example ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))


### Miscellaneous

* Added link to Github releases on the settings page when a new update is available ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))
* Current size of the local mod cache is now shown on the settings page ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))
* When updating a mod, the existing JASM_ModConfig will take precedence over settings taken from GameBanana ([65b580b](https://github.com/Jorixon/JASM/commit/65b580b73534914ebf448fdbd38f3f2af0852677))

## [2.15.0](https://github.com/Jorixon/JASM/compare/v2.14.3...v2.15.0) (2024-09-13)


### Features

* **Genshin:** Added Nilou skin and Kirara skin ([c17fe45](https://github.com/Jorixon/JASM/commit/c17fe45574d27044d9a21dbb4ee862b2c51bce4c))
* Save space in CharacterDetailsPage by making the first and second columns use less space ([#251](https://github.com/Jorixon/JASM/issues/251)) ([2204c06](https://github.com/Jorixon/JASM/commit/2204c06ab5f10915571bbfe6861f2084688d1cb5))
* Updated Simplified Chinese Translation ([#247](https://github.com/Jorixon/JASM/issues/247)) ([6c2aa4c](https://github.com/Jorixon/JASM/commit/6c2aa4cf3316c624c7fc1008bf7a8d871ab84d25))
* **ZZZ:** Added partial Spanish (Argentina) translation ([#238](https://github.com/Jorixon/JASM/issues/238)) ([b48ccf3](https://github.com/Jorixon/JASM/commit/b48ccf312a6e10c8e46e5d700a9dcf247054c118))


### Miscellaneous

* Updated application packages ([#254](https://github.com/Jorixon/JASM/issues/254)) ([c17fe45](https://github.com/Jorixon/JASM/commit/c17fe45574d27044d9a21dbb4ee862b2c51bce4c))
* Updated WinAppSDK to 1.6 ([c17fe45](https://github.com/Jorixon/JASM/commit/c17fe45574d27044d9a21dbb4ee862b2c51bce4c))

## [2.14.3](https://github.com/Jorixon/JASM/compare/v2.14.2...v2.14.3) (2024-08-26)


### Miscellaneous

* Exclude Elevator.exe from default release build ([#245](https://github.com/Jorixon/JASM/issues/245)) ([d699f7a](https://github.com/Jorixon/JASM/commit/d699f7a23ea5d7af3646cad99e1bca30c1f6fadd))
* **WuWu:** Added Zhezhi and Xiangliyao ([#244](https://github.com/Jorixon/JASM/issues/244)) Thanks @Moonholder ([6fb1f42](https://github.com/Jorixon/JASM/commit/6fb1f428b51844db8fc04b0f43f6dab1654de3da))

## [2.14.2](https://github.com/Jorixon/JASM/compare/v2.14.1...v2.14.2) (2024-08-20)


### Miscellaneous

* Revert package update in Elevator, might help with AV incorrect detection ([#239](https://github.com/Jorixon/JASM/issues/239)) ([22378a6](https://github.com/Jorixon/JASM/commit/22378a63299e53582c40f346fba1d6b792982513))

## [2.14.1](https://github.com/Jorixon/JASM/compare/v2.14.0...v2.14.1) (2024-08-20)


### Miscellaneous

* **ZZZ:** Added Burnice ([#235](https://github.com/Jorixon/JASM/issues/235)) Thanks @Pyrageis ([42e42e0](https://github.com/Jorixon/JASM/commit/42e42e0aac4e0fd57bc56ceffe67ef47fdb9693d))

## [2.14.0](https://github.com/Jorixon/JASM/compare/v2.13.3...v2.14.0) (2024-08-11)


### Features

* Create and run custom commands from within JASM ([#222](https://github.com/Jorixon/JASM/issues/222)) ([5ea97ef](https://github.com/Jorixon/JASM/commit/5ea97efcc2b03f86562d1f5349b948c35224150a))


### Miscellaneous

* Added missing ZZZ characters ([5ea97ef](https://github.com/Jorixon/JASM/commit/5ea97efcc2b03f86562d1f5349b948c35224150a))

## [2.13.3](https://github.com/Jorixon/JASM/compare/v2.13.2...v2.13.3) (2024-08-04)


### Miscellaneous

* Now possible to toggle whether JASM remembers window size and window position ([#229](https://github.com/Jorixon/JASM/issues/229)) ([79f901f](https://github.com/Jorixon/JASM/commit/79f901f31b44bda2c8be468adfe94a474894d3ca))

## [2.13.2](https://github.com/Jorixon/JASM/compare/v2.13.1...v2.13.2) (2024-08-02)


### Miscellaneous

* Added more error handling to Auto Updater application ([05b3339](https://github.com/Jorixon/JASM/commit/05b3339447c8f0c72b18e117e4247d6144d7346f))

## [2.13.1](https://github.com/Jorixon/JASM/compare/v2.13.0...v2.13.1) (2024-08-01)


### Miscellaneous

* Add characters for Genshin (4.8 - 5.0) and HSR (2.4 - 2.5) ([#224](https://github.com/Jorixon/JASM/issues/224)) Thanks [@jeffvli](https://github.com/jeffvli) ([39b5dd7](https://github.com/Jorixon/JASM/commit/39b5dd7e86f0cefdbe9fc97127dd7007eaee01e6))
* Update Genshin Game Localization(zh-cn) to 4.8 ([#223](https://github.com/Jorixon/JASM/issues/223)) Thanks [@kanonmelodis](https://github.com/kanonmelodis) ([3ff9e30](https://github.com/Jorixon/JASM/commit/3ff9e305f5dc9439e27178eb4c01556bd82eddd2))

## [2.13.0](https://github.com/Jorixon/JASM/compare/v2.12.2...v2.13.0) (2024-07-25)


### Features

* Add sort options to character gallery view ([#215](https://github.com/Jorixon/JASM/issues/215)) Thanks [@jeffvli](https://github.com/jeffvli) ([c4c02f3](https://github.com/Jorixon/JASM/commit/c4c02f3f273458d8dae2c35c4d771c1eb1a4c802))
* Support deleting mod in gallery view ([#213](https://github.com/Jorixon/JASM/issues/213)) Thanks [@yuukidach](https://github.com/yuukidach) ([4a1744e](https://github.com/Jorixon/JASM/commit/4a1744ec8705290c55d6aa81336b4a63c5551c55))

## [2.12.2](https://github.com/Jorixon/JASM/compare/v2.12.1...v2.12.2) (2024-07-23)


### Miscellaneous

* Added all supported games to the quick switch menu (https://github.com/Jorixon/JASM/issues/210) Thanks [@jeffvli](https://github.com/jeffvli) ([afcd8a8](https://github.com/Jorixon/JASM/commit/afcd8a8ea850373477ed67394aed05d73e4832e4))


### Code Refactoring

* Limited the number of active tasks queued at the same time in ModUpdateAvailableChecker. This should improve performance when checking for mod updates with a large number of mods. ([#214](https://github.com/Jorixon/JASM/issues/214)) ([8364204](https://github.com/Jorixon/JASM/commit/8364204fd2fc873f8eb96c05584760325ac3bc1e))

## [2.12.1](https://github.com/Jorixon/JASM/compare/v2.12.0...v2.12.1) (2024-07-23)


### Miscellaneous

* Added Russian translation to Genshin and Honkai game related text ([d7f7751](https://github.com/Jorixon/JASM/commit/d7f77512a74105911ee1ad249c8134ec27b8eccc))

## [2.12.0](https://github.com/Jorixon/JASM/compare/v2.11.0...v2.12.0) (2024-07-11)


### Features

* Added ZZZ support ([#205](https://github.com/Jorixon/JASM/issues/205)) Thanks @Pyrageis ([41b2497](https://github.com/Jorixon/JASM/commit/41b24979f8e86a4a245f45a699101ce582d26403))


### Bug Fixes

* Mod update notification would always be shown for first update check for new mod ([#205](https://github.com/Jorixon/JASM/issues/205)) ([86a96e5](https://github.com/Jorixon/JASM/commit/86a96e5214b6d828d9306e5e0940b96f84c8c094))


### Miscellaneous

* Added logging to auto updater ([86f0697](https://github.com/Jorixon/JASM/commit/86f06975a0303cfabf61e079f627ea503391cda4))
* Changed validation check for model import loader exe name ([#205](https://github.com/Jorixon/JASM/issues/205)) ([86a96e5](https://github.com/Jorixon/JASM/commit/86a96e5214b6d828d9306e5e0940b96f84c8c094))

## [2.11.0](https://github.com/Jorixon/JASM/compare/v2.10.1...v2.11.0) (2024-07-04)


### Features

* Non-fatal exceptions no longer close the main window ([#203](https://github.com/Jorixon/JASM/issues/203)) ([8c7bd16](https://github.com/Jorixon/JASM/commit/8c7bd164cf582740ca7b3d08e1fc1e63df6f6369))


### Miscellaneous

* Added some Russian translations. Thanks for the help Haosy ([8c7bd16](https://github.com/Jorixon/JASM/commit/8c7bd164cf582740ca7b3d08e1fc1e63df6f6369))
* Updated most app packages including WinAppSdk ([8c7bd16](https://github.com/Jorixon/JASM/commit/8c7bd164cf582740ca7b3d08e1fc1e63df6f6369))


### Code Refactoring

* Removed old code that was used to make api calls and check for mod updates ([8c7bd16](https://github.com/Jorixon/JASM/commit/8c7bd164cf582740ca7b3d08e1fc1e63df6f6369))

## [2.10.1](https://github.com/Jorixon/JASM/compare/v2.10.0...v2.10.1) (2024-06-06)


### Miscellaneous

* Updated "reorganize mods" tooltip on startup page ([4288708](https://github.com/Jorixon/JASM/commit/42887087cba0ca8f164b1664a78f58de7469cba9))

## [2.10.0](https://github.com/Jorixon/JASM/compare/v2.9.1...v2.10.0) (2024-06-05)


### Features

* Wuthering Waves support ([#192](https://github.com/Jorixon/JASM/issues/192)) ([697ccf7](https://github.com/Jorixon/JASM/commit/697ccf745434b402e022f2ccc9d442ae0b41fdef))

## [2.9.1](https://github.com/Jorixon/JASM/compare/v2.9.0...v2.9.1) (2024-06-03)


### Miscellaneous

* **Genshin:** Moved Clorinde and Sigewinne to characters, added Sethos character and added missing weapons ([#190](https://github.com/Jorixon/JASM/issues/190)) ([1c11e31](https://github.com/Jorixon/JASM/commit/1c11e31ff650276ee501ae9d65313c8dcc102764))
* Updated WinAppSdk to 1.5.3 ([b8c8d61](https://github.com/Jorixon/JASM/commit/b8c8d61754ce60645ee42bb10ed53b9348bbb004))

## [2.9.0](https://github.com/Jorixon/JASM/compare/v2.8.0...v2.9.0) (2024-05-05)


### Features

* Added first iteration of the mod gallery view ([#180](https://github.com/Jorixon/JASM/issues/180)) ([461a91f](https://github.com/Jorixon/JASM/commit/461a91fa3caf97877673cfa15c9b69e0eff03229))


### Miscellaneous

* Added HSR 2.2-2.3 characters ([#182](https://github.com/Jorixon/JASM/issues/182)) ([3c519cc](https://github.com/Jorixon/JASM/commit/3c519ccff7d59f91b826a2fab7df66e2cbdefb5d))
* **ModInstaller:** "Enable only this mod" checkbox defaults to off for multi mod characters ([9aa90a9](https://github.com/Jorixon/JASM/commit/9aa90a9fb1217029051599b3e00146e293bc7ccd))

## [2.8.0](https://github.com/Jorixon/JASM/compare/v2.7.0...v2.8.0) (2024-04-21)


### Features

* Now possible to download mods directly in the "Update available" / "New mod files" window ([#177](https://github.com/Jorixon/JASM/issues/177)) ([8c7ed5f](https://github.com/Jorixon/JASM/commit/8c7ed5f3fe81f347d6da03c29906f28430b15cac))

## [2.7.0](https://github.com/Jorixon/JASM/compare/v2.6.3...v2.7.0) (2024-04-20)


### Features

* Now possible to quickly switch presets from the characters overview page ([#176](https://github.com/Jorixon/JASM/issues/176)) ([9731655](https://github.com/Jorixon/JASM/commit/9731655d86ae70b079d0c24b87c8beb490541983))


### Miscellaneous

* Updated WinAppSdk and a few other packages ([#174](https://github.com/Jorixon/JASM/issues/174)) ([4289cda](https://github.com/Jorixon/JASM/commit/4289cda936d9c4d88fabb4d2f9caf981a1e5f360))


### Continuous Integration

* Added Self Contained build to releases ([9731655](https://github.com/Jorixon/JASM/commit/9731655d86ae70b079d0c24b87c8beb490541983))

## [2.6.3](https://github.com/Jorixon/JASM/compare/v2.6.2...v2.6.3) (2024-04-01)


### Miscellaneous

* Improved mod enabling logic during mod install ([#167](https://github.com/Jorixon/JASM/issues/167)) ([7498afb](https://github.com/Jorixon/JASM/commit/7498afb83948ad4967c50266b3d354637909c601)) Thanks @Davoleo 

## [2.6.2](https://github.com/Jorixon/JASM/compare/v2.6.1...v2.6.2) (2024-03-31)


### Miscellaneous

* Added Waverider and Xingqiu skin Bamboo Rain ([#168](https://github.com/Jorixon/JASM/issues/168)) ([c978d06](https://github.com/Jorixon/JASM/commit/c978d069434a837c487164fc387370f93b875eb4))
* Changed NPC and Weapon icons ([2176bfb](https://github.com/Jorixon/JASM/commit/2176bfbcf16f6fb1bb5bab33933fdcc97c3869ba))

## [2.6.1](https://github.com/Jorixon/JASM/compare/v2.6.0...v2.6.1) (2024-03-29)


### Bug Fixes

* Pasting image from clipboard was saved as .bitmap when .png format was available ([81eb571](https://github.com/Jorixon/JASM/commit/81eb571c68a24fd8ffb180974538776b9c3837f7))


### Miscellaneous

* Added presets overview ([#162](https://github.com/Jorixon/JASM/issues/162)) ([442a164](https://github.com/Jorixon/JASM/commit/442a16470478e35bcf1cff999cfed41a5d31a39b))
* Possible set preset as Read Only ([442a164](https://github.com/Jorixon/JASM/commit/442a16470478e35bcf1cff999cfed41a5d31a39b))
* Possible to manually retrieve/refresh mod info when installing a mod ([668883c](https://github.com/Jorixon/JASM/commit/668883c607847c45125c1529253d2c33e1f4e9b6))

## [2.6.0](https://github.com/Jorixon/JASM/compare/v2.5.0...v2.6.0) (2024-03-26)


### Features

* Mod Presets and Persisting of Mod Preferences ([#160](https://github.com/Jorixon/JASM/issues/160)) ([2b0bc5e](https://github.com/Jorixon/JASM/commit/2b0bc5e930987f290b59a8e708f4fc138fd1138c))


### Miscellaneous

* Detect Script.ini files ([78cd6f5](https://github.com/Jorixon/JASM/commit/78cd6f5048762de8fadedd1f536733707ccaae3f))

## [2.5.0](https://github.com/Jorixon/JASM/compare/v2.4.0...v2.5.0) (2024-03-23)


### Features

* Possible to pick, copy and paste mod image during mod install ([#157](https://github.com/Jorixon/JASM/issues/157)) ([b143296](https://github.com/Jorixon/JASM/commit/b14329630a6208fcb736f73f8cdcf218a62e7747))


### Bug Fixes

* Potential fix for NullReferenceException when navigating to character ([8cc90c2](https://github.com/Jorixon/JASM/commit/8cc90c2b840c447748e1adb6d4c70288ce4b2e4b))


### Miscellaneous

* Possible to set mod installer to always on top ([b143296](https://github.com/Jorixon/JASM/commit/b14329630a6208fcb736f73f8cdcf218a62e7747))
* Updated WinAppSDK and .NET ([#159](https://github.com/Jorixon/JASM/issues/159)) ([9bbd739](https://github.com/Jorixon/JASM/commit/9bbd739a0a404ad21f31a091a6de9a8944237d3a))

## [2.4.0](https://github.com/Jorixon/JASM/compare/v2.3.0...v2.4.0) (2024-03-23)


### Features

* Now possible to enable Character skins as separate characters ([#153](https://github.com/Jorixon/JASM/issues/153)) ([491f4bb](https://github.com/Jorixon/JASM/commit/491f4bb10aa6bdf3ea19bad416c8fa1dd8bedacf))


### Bug Fixes

* Check if WebView2 is available before using it ([#135](https://github.com/Jorixon/JASM/issues/135)) ([1bba6e6](https://github.com/Jorixon/JASM/commit/1bba6e6e77a8586678708e962b4e14a89608eac0))
* Not being able to set character override for mods ([#156](https://github.com/Jorixon/JASM/issues/156)) ([de28cca](https://github.com/Jorixon/JASM/commit/de28cca00fd8cdc5de203dbe20b497391bc6d456))


### Miscellaneous

* Added Arlecchino and various npcs ([#149](https://github.com/Jorixon/JASM/issues/149)) ([9b882e2](https://github.com/Jorixon/JASM/commit/9b882e229f0a144b604582f47f484758090db400))
* Added Verdict weapon ([#154](https://github.com/Jorixon/JASM/issues/154)) ([0be089e](https://github.com/Jorixon/JASM/commit/0be089e68ad7ce89208f7555f8be01b3f5c699be))

## [2.3.0](https://github.com/Jorixon/JASM/compare/v2.2.0...v2.3.0) (2024-03-13)


### Features

* Quick switch button added for switching between games ([#138](https://github.com/Jorixon/JASM/issues/138)) ([ec8adc2](https://github.com/Jorixon/JASM/commit/ec8adc2db04f51f4288ae952a92b832d257956ac))
* When navigating back from a character page to the character overview, it will now scroll that character into view ([ec8adc2](https://github.com/Jorixon/JASM/commit/ec8adc2db04f51f4288ae952a92b832d257956ac))


### Bug Fixes

* Potential fix for crash when navigating to character after mod install ([ec8adc2](https://github.com/Jorixon/JASM/commit/ec8adc2db04f51f4288ae952a92b832d257956ac))


### Miscellaneous

* Added Ganyu and Shenhe skins ([1499042](https://github.com/Jorixon/JASM/commit/1499042f3a138992f794421310d0e7285ea21e80))
* Redid Date Added sorting logic ([ec8adc2](https://github.com/Jorixon/JASM/commit/ec8adc2db04f51f4288ae952a92b832d257956ac))
* Reworked application cleanup and exit process ([#141](https://github.com/Jorixon/JASM/issues/141)) ([da9e65f](https://github.com/Jorixon/JASM/commit/da9e65f895e25fb8167ff178c5cc4fb9f6c0bf37))

## [2.2.0](https://github.com/Jorixon/JASM/compare/v2.1.2...v2.2.0) (2024-03-10)


### Reverts

* No longer publish as single file due to new (WinAppSDK?) bug ([#136](https://github.com/Jorixon/JASM/issues/136)) ([634692a](https://github.com/Jorixon/JASM/commit/634692a1b9d26f84fb2792b53f1fda5585359c67))


### Features

* Ability to choose .ini file for mods or to ignore it ([#126](https://github.com/Jorixon/JASM/issues/126)) ([8401d7d](https://github.com/Jorixon/JASM/commit/8401d7d41d712e57c3e1fe684aad92031561698b))


### Miscellaneous

* Added Chiori, hsr 2.1 characters, hsr character info, typo fixes ([#134](https://github.com/Jorixon/JASM/issues/134)) ([6f05ee6](https://github.com/Jorixon/JASM/commit/6f05ee672987f4079fb61254f658e06e37bef136)) Thanks @Pyrageis 
* Introduce Penacony and its characters ([#132](https://github.com/Jorixon/JASM/issues/132)) ([b59e3d9](https://github.com/Jorixon/JASM/commit/b59e3d92ebb4fc8ad4ebe5c4d1cbdbb1d7d35a33)) Thanks @EffortlessFury 
* Updated WinAppSdk to 1.5 and som other packages ([ae8947e](https://github.com/Jorixon/JASM/commit/ae8947e7a79cd2c204d7dd60e27eb33c7e082e9a))

## [2.1.2](https://github.com/Jorixon/JASM/compare/v2.1.1...v2.1.2) (2024-01-31)


### Miscellaneous

* Added characters Gaming and Xianyun ([0a41481](https://github.com/Jorixon/JASM/commit/0a41481b430584f4dd10a0a9241b5cd632b31ebb))

## [2.1.1](https://github.com/Jorixon/JASM/compare/v2.1.0...v2.1.1) (2024-01-28)


### Miscellaneous

* Added aditional error handling for mod update background checker ([74f3cc7](https://github.com/Jorixon/JASM/commit/74f3cc77e5a0522a4fdfba712cbb2874fb75aa6c))
* Added some additional error handling when picking 3dmigoto/genshin process ([a940dc7](https://github.com/Jorixon/JASM/commit/a940dc75276bd45d3c9709fb42ea355c527745fb))
* Updated readme and adjusted build settings ([b754ec2](https://github.com/Jorixon/JASM/commit/b754ec28d2b49fbd62bc513930b6457212077095))
* Updated WinAppSDK ([39086ab](https://github.com/Jorixon/JASM/commit/39086ab23bc67f7eadf4b5e39cfcf2f64323644d))

## [2.1.0](https://github.com/Jorixon/JASM/compare/v2.0.0...v2.1.0) (2024-01-08)


### Features

* Now possible to disable all other mods while activating the new mod when installing a new mod ([#116](https://github.com/Jorixon/JASM/issues/116))  ([9130f0c](https://github.com/Jorixon/JASM/commit/9130f0c15b75ac93bc96b0544ab9dfb24960b22e))


### Bug Fixes

* Potential fix for crash when JASM looks for other running instances of itself ([#118](https://github.com/Jorixon/JASM/issues/118)) ([20fafc1](https://github.com/Jorixon/JASM/commit/20fafc1b5480a7df39dce81bd99710da7e8ededd))
* Potential fix for deleting mods freezing the app ([9130f0c](https://github.com/Jorixon/JASM/commit/9130f0c15b75ac93bc96b0544ab9dfb24960b22e))


### Miscellaneous

* Changed restart logic to use winappsdk to restart app. Should hopefully make it more stable ([#114](https://github.com/Jorixon/JASM/issues/114)) ([d7044dd](https://github.com/Jorixon/JASM/commit/d7044ddeb0fdff49762bc2e5ee3bd047c2b9e88e))


### Code Refactoring

* Fixed typo in App Management in folder name / namespace ([d7044dd](https://github.com/Jorixon/JASM/commit/d7044ddeb0fdff49762bc2e5ee3bd047c2b9e88e))
* Redid notifications and updated namespaces ([9130f0c](https://github.com/Jorixon/JASM/commit/9130f0c15b75ac93bc96b0544ab9dfb24960b22e))

## [2.0.0](https://github.com/Jorixon/JASM/compare/v1.9.2...v2.0.0) (2024-01-06)


### ⚠ BREAKING CHANGES

* Redid Folder structure ([#109](https://github.com/Jorixon/JASM/issues/109))

### Features

* Added Mod counter on overview and sort by mod count ([62622a6](https://github.com/Jorixon/JASM/commit/62622a6399dd3d595d6880e2902fdfb2945ee8b2))
* Character/ModObject folders are now created on demand ([62622a6](https://github.com/Jorixon/JASM/commit/62622a6399dd3d595d6880e2902fdfb2945ee8b2))
* Redid Folder structure ([#109](https://github.com/Jorixon/JASM/issues/109)) ([62622a6](https://github.com/Jorixon/JASM/commit/62622a6399dd3d595d6880e2902fdfb2945ee8b2))


### Miscellaneous

* Added "Date Added" to grid in CharacterDetails page ([62622a6](https://github.com/Jorixon/JASM/commit/62622a6399dd3d595d6880e2902fdfb2945ee8b2))
* Added Chevreuse ([#110](https://github.com/Jorixon/JASM/issues/110)) ([4ee26d6](https://github.com/Jorixon/JASM/commit/4ee26d61ad622ba9e508b3c3396e13ffc39c2904))


### Code Refactoring

* Background tasks now use the LongRunning option ([4ee26d6](https://github.com/Jorixon/JASM/commit/4ee26d61ad622ba9e508b3c3396e13ffc39c2904))

## [1.9.2](https://github.com/Jorixon/JASM/compare/v1.9.1...v1.9.2) (2023-12-06)


### Bug Fixes

* Crash window showing on shutdown ([88ab01b](https://github.com/Jorixon/JASM/commit/88ab01b7f52bc9903caae645deaa9a3669a15d9a))

## [1.9.1](https://github.com/Jorixon/JASM/compare/v1.9.0...v1.9.1) (2023-12-02)


### Bug Fixes

* Possible fix for mod folder names containing " ä " or similar characters, causing mod preview image to fail to load ([d184123](https://github.com/Jorixon/JASM/commit/d184123bb158dbd5c805d31818657e5ff7817bbf))


### Tweaks

* Made automatic mod resorting a bit stricter when checking folder name and internal name ([d184123](https://github.com/Jorixon/JASM/commit/d184123bb158dbd5c805d31818657e5ff7817bbf))


### Miscellaneous

* Author now visibly in mod grid ([d184123](https://github.com/Jorixon/JASM/commit/d184123bb158dbd5c805d31818657e5ff7817bbf))
* More npcs and images ([d184123](https://github.com/Jorixon/JASM/commit/d184123bb158dbd5c805d31818657e5ff7817bbf))
* Updated WinAppSDK and a few other packages ([#102](https://github.com/Jorixon/JASM/issues/102)) ([d184123](https://github.com/Jorixon/JASM/commit/d184123bb158dbd5c805d31818657e5ff7817bbf))

## [1.9.0](https://github.com/Jorixon/JASM/compare/v1.8.1...v1.9.0) (2023-11-29)


### Features

* Added Weapons category([#95](https://github.com/Jorixon/JASM/issues/95)) ([6c55bf3](https://github.com/Jorixon/JASM/commit/6c55bf36b1d2492537ff4661b8a76b1d85497547))
* Category support. Added empty objects and minimal npcs categories. ([#93](https://github.com/Jorixon/JASM/issues/93)) ([7349b41](https://github.com/Jorixon/JASM/commit/7349b41347ddc1d9c843afdabed4f71ddfd26035))
* The Elevator process will now automatically refresh mods in game when enabling/disabling mods in JASM ([6c55bf3](https://github.com/Jorixon/JASM/commit/6c55bf36b1d2492537ff4661b8a76b1d85497547))


### Bug Fixes

* Honkai star rail 3DMigotoLoader not starting as admin. Now checking the "run this program as an administrator" on the file "3DMigotoLoader.exe" should start it as admin, this worked for me at least ([7349b41](https://github.com/Jorixon/JASM/commit/7349b41347ddc1d9c843afdabed4f71ddfd26035))


### Tweaks

* Added some more info to the "mod added" notification and "mod moved" notification. ([7349b41](https://github.com/Jorixon/JASM/commit/7349b41347ddc1d9c843afdabed4f71ddfd26035))


### Miscellaneous

* Added more tooltips around the app and some minor text changes ([6c55bf3](https://github.com/Jorixon/JASM/commit/6c55bf36b1d2492537ff4661b8a76b1d85497547))
* Minor improvements to the underlying code of the Mod installer helper ([7349b41](https://github.com/Jorixon/JASM/commit/7349b41347ddc1d9c843afdabed4f71ddfd26035))

## [1.8.1](https://github.com/Jorixon/JASM/compare/v1.8.0...v1.8.1) (2023-11-24)


### Bug Fixes

* JASM crashing on first time startup ([c3048b4](https://github.com/Jorixon/JASM/commit/c3048b40faaf3cd2984884e44fcfd54392f7ee06))

## [1.8.0](https://github.com/Jorixon/JASM/compare/v1.7.0...v1.8.0) (2023-11-24)


### Features

* Mod install helper ([#89](https://github.com/Jorixon/JASM/issues/89)) ([7db7253](https://github.com/Jorixon/JASM/commit/7db725343b9cbe1021ec5984c822d8a7f974a3d8))


### Bug Fixes

* Bug where update notification was connected to character not the mod ([368ef77](https://github.com/Jorixon/JASM/commit/368ef77faa8732a06d0dc80c3470983bc0f0162e))


### Miscellaneous

* Added a simple mods overview page ([ee277e0](https://github.com/Jorixon/JASM/commit/ee277e0ba81bdb2c9fed306b0424f5e4b49505e3))
* Added ModNotifications cleanup ([368ef77](https://github.com/Jorixon/JASM/commit/368ef77faa8732a06d0dc80c3470983bc0f0162e))
* Better handling of invalid jasmConfig, invalid is renamed and new one is created ([7db7253](https://github.com/Jorixon/JASM/commit/7db725343b9cbe1021ec5984c822d8a7f974a3d8))
* More redundant handling of Id in jasm_modconfig ([#88](https://github.com/Jorixon/JASM/issues/88)) ([368ef77](https://github.com/Jorixon/JASM/commit/368ef77faa8732a06d0dc80c3470983bc0f0162e))


### Code Refactoring

* Redid Mod update checker ([#86](https://github.com/Jorixon/JASM/issues/86)) ([ee277e0](https://github.com/Jorixon/JASM/commit/ee277e0ba81bdb2c9fed306b0424f5e4b49505e3))

## [1.7.0](https://github.com/Jorixon/JASM/compare/v1.6.3...v1.7.0) (2023-11-15)


### Features

* Honkai Star Rail support added ([#83](https://github.com/Jorixon/JASM/issues/83)) ([05c4d86](https://github.com/Jorixon/JASM/commit/05c4d862e1e1c70d1b9234dc9c05786314feff8f))


### Bug Fixes

* Unable to restart app when switching game ([a8d59e2](https://github.com/Jorixon/JASM/commit/a8d59e2dd77fa7f115c0f7e62e1d6d1e7978c150))

## [1.6.3](https://github.com/Jorixon/JASM/compare/v1.6.2...v1.6.3) (2023-11-11)


### Bug Fixes

* JASM window being permanently hidden if closed while it was minimized ([ed7fb6c](https://github.com/Jorixon/JASM/commit/ed7fb6ce941c3989f609865fc2ebbc023bf2d0b8))


### Miscellaneous

* JASM will now check if there are other JASM instances running before starting ([ed7fb6c](https://github.com/Jorixon/JASM/commit/ed7fb6ce941c3989f609865fc2ebbc023bf2d0b8))


### Continuous Integration

* Calculate checksum for archive during build ([#81](https://github.com/Jorixon/JASM/issues/81)) ([735d86e](https://github.com/Jorixon/JASM/commit/735d86e19cf5057e8959b8ba3808f38e816368d6))

## [1.6.2](https://github.com/Jorixon/JASM/compare/v1.6.1...v1.6.2) (2023-11-11)


### Bug Fixes

* Automatic reorganization of mods was bugged. This led to (almost) all mods being placed in the "Others" folder ([bb2b0df](https://github.com/Jorixon/JASM/commit/bb2b0dfa6931b2b10e118665287bdeb2f2fdcb93))


### Miscellaneous

* Ability to use mouse 4 and mouse 5 to navigate backward and forward ([d3647d4](https://github.com/Jorixon/JASM/commit/d3647d4b427293fdb2a5420626ab7a2d3f3f4ddd))
* JASM now remembers its last window posistion and if maximized ([aa09b3c](https://github.com/Jorixon/JASM/commit/aa09b3c74f6be157fbd704621440a4da712fe945))

## [1.6.1](https://github.com/Jorixon/JASM/compare/v1.6.0...v1.6.1) (2023-11-10)


### Bug Fixes

* Auto Updater failing, due to being unable to delete WebView2 files ([34d0587](https://github.com/Jorixon/JASM/commit/34d0587c86deb48db566f2c8a78a2856753b2c43))

## [1.6.0](https://github.com/Jorixon/JASM/compare/v1.5.0...v1.6.0) (2023-11-10)


### Features

* JASM will now auto detect image in mod folder, looks for images in this order 1. ".jasm_cover" 2. "preview" 3. "cover" ([f05043c](https://github.com/Jorixon/JASM/commit/f05043c9de954064f5bebc9306e1ca548f9ad496))
* JASM will now check gamebanana urls for new mod files. It does this by checking if there are any new mods since the last check. ([#78](https://github.com/Jorixon/JASM/issues/78)) ([f05043c](https://github.com/Jorixon/JASM/commit/f05043c9de954064f5bebc9306e1ca548f9ad496))


### Bug Fixes

* Unable to search for deactivated characters in the character manager page ([1f3ff34](https://github.com/Jorixon/JASM/commit/1f3ff34010ba345e0b3a3bb323ba3b11cf82deb0))


### Miscellaneous

* Added easter egg because idk ([f05043c](https://github.com/Jorixon/JASM/commit/f05043c9de954064f5bebc9306e1ca548f9ad496))
* Reduced the number of loose files in JASM folder ([f05043c](https://github.com/Jorixon/JASM/commit/f05043c9de954064f5bebc9306e1ca548f9ad496))

## [1.5.0](https://github.com/Jorixon/JASM/compare/v1.4.6...v1.5.0) (2023-10-31)


### Features

* Ability to change display name of characters and disable characters ([#66](https://github.com/Jorixon/JASM/issues/66)) ([691baa9](https://github.com/Jorixon/JASM/commit/691baa9ef1ea750d40815ecad11ee9dee757fab6))


### Miscellaneous

* Auto Updater now checks for windows system folders in the jasm directory before updating ([3fa8758](https://github.com/Jorixon/JASM/commit/3fa875861e7dafc85abcbbbba22de113674ae5b1))
* Laid the foundation for HSR support and localization of game related text like character names ([691baa9](https://github.com/Jorixon/JASM/commit/691baa9ef1ea750d40815ecad11ee9dee757fab6))
* Renamed Travelers to their respective canon names and changed their image ([691baa9](https://github.com/Jorixon/JASM/commit/691baa9ef1ea750d40815ecad11ee9dee757fab6))

## [1.4.6](https://github.com/Jorixon/JASM/compare/v1.4.5...v1.4.6) (2023-10-22)


### Miscellaneous

* Added Wriothesley Character ([6a7943f](https://github.com/Jorixon/JASM/commit/6a7943fe0b5c518cd42a0e61df005f24a77cd694))
* Changed Auto Updater .NET version from 6 to 7 ([ce53022](https://github.com/Jorixon/JASM/commit/ce530223228b3e133218d93a50868775cb2223c2))

## [1.4.5](https://github.com/Jorixon/JASM/compare/v1.4.4...v1.4.5) (2023-10-22)


### Bug Fixes

* KeySwaps not loading when the mod's filepath changed ([#69](https://github.com/Jorixon/JASM/issues/69)) ([b69e24c](https://github.com/Jorixon/JASM/commit/b69e24ce7904ea6070559ec735a71651f74b3dc3))


### Miscellaneous

* Updated WinAppSDK to Version 1.4.2 (1.4.231008000) ([b69e24c](https://github.com/Jorixon/JASM/commit/b69e24ce7904ea6070559ec735a71651f74b3dc3))

## [1.4.4](https://github.com/Jorixon/JASM/compare/v1.4.3...v1.4.4) (2023-10-09)


### Bug Fixes

* JASM will no longer crash if you move 3Dmigoto folder without changing it in the settings ([b334e97](https://github.com/Jorixon/JASM/commit/b334e970eda8ecf9328056186365c5703694a92a))


### Tweaks

* Improved key relevance in character search ([b334e97](https://github.com/Jorixon/JASM/commit/b334e970eda8ecf9328056186365c5703694a92a))


### Miscellaneous

* Ability to disable all mods as a part of first time startup ([b334e97](https://github.com/Jorixon/JASM/commit/b334e970eda8ecf9328056186365c5703694a92a))
* An error window is now shown on crash/exceptions ([b334e97](https://github.com/Jorixon/JASM/commit/b334e970eda8ecf9328056186365c5703694a92a))


### Code Refactoring

* Refactored large parts of the code related to SkinMod ([#63](https://github.com/Jorixon/JASM/issues/63)) ([b334e97](https://github.com/Jorixon/JASM/commit/b334e970eda8ecf9328056186365c5703694a92a))

## [1.4.3](https://github.com/Jorixon/JASM/compare/v1.4.2...v1.4.3) (2023-10-04)


### Bug Fixes

* Multiple mod's active warning shown even if character skin was overridden for the mod ([e52b307](https://github.com/Jorixon/JASM/commit/e52b307bb3963780584bb1621535efe2232aea7f))


### Tweaks

* Added more filtering options to character overview ([fe8dd68](https://github.com/Jorixon/JASM/commit/fe8dd68570265e50053108b0e75edd7dbb04aed1))
* Minor QOL improvements to ModGrid sorting ([#52](https://github.com/Jorixon/JASM/issues/52)) ([fe8dd68](https://github.com/Jorixon/JASM/commit/fe8dd68570265e50053108b0e75edd7dbb04aed1))


### Miscellaneous

* Added JASM auto updater ([#55](https://github.com/Jorixon/JASM/issues/55)) ([e52b307](https://github.com/Jorixon/JASM/commit/e52b307bb3963780584bb1621535efe2232aea7f))
* Added Neuvillette ([c42c7f4](https://github.com/Jorixon/JASM/commit/c42c7f416d9d81731974066e46dab3755d5206bf))
* Added some simplified Chinese translations to Startup page and Settings page. This is mostly a proof of concept and was translated trough chatGPT. Language can be changed on the settings page. ([fe8dd68](https://github.com/Jorixon/JASM/commit/fe8dd68570265e50053108b0e75edd7dbb04aed1))


### Code Refactoring

* Major refactoring of code related to Character Overview sorting and filtering. ([fe8dd68](https://github.com/Jorixon/JASM/commit/fe8dd68570265e50053108b0e75edd7dbb04aed1))

## [1.4.2](https://github.com/Jorixon/JASM/compare/v1.4.1...v1.4.2) (2023-09-30)


### Bug Fixes

* Image failing to load after disabling/enabling mod ([#48](https://github.com/Jorixon/JASM/issues/48)) ([352de20](https://github.com/Jorixon/JASM/commit/352de20a839d4724e621d52ba1dd8ca4df41b3bf))
* Issue where the delete button on the flyout was not clickable if it was infront of the window titlebar ([#50](https://github.com/Jorixon/JASM/issues/50)) ([1fd5495](https://github.com/Jorixon/JASM/commit/1fd54951794d3cdd0dce86bf222c42670d109598))

## [1.4.1](https://github.com/Jorixon/JASM/compare/v1.4.0...v1.4.1) (2023-09-25)


### Miscellaneous

* Added a warning popup if JASM is running with administrator privileges, can be turned off ([#46](https://github.com/Jorixon/JASM/issues/46)) ([93e7a08](https://github.com/Jorixon/JASM/commit/93e7a0850f89b1b049c9d26022c346a7537cc3a9))
* Added missing skin for Klee, Ayaka and Kaeya ([#44](https://github.com/Jorixon/JASM/issues/44)) ([dff8ec0](https://github.com/Jorixon/JASM/commit/dff8ec05861171c252c7c143647e2d3e1bf4821a))
* **Dependencies:** Updated WinAppSDK and WinUIEx ([93e7a08](https://github.com/Jorixon/JASM/commit/93e7a0850f89b1b049c9d26022c346a7537cc3a9))

## [1.4.0](https://github.com/Jorixon/JASM/compare/v1.3.0...v1.4.0) (2023-09-24)


### Features

* Recently added mods are marked with an icon to make it easier to see what mod was just added ([be0947b](https://github.com/Jorixon/JASM/commit/be0947b9cad897da9c123633b0a14664f44793b2))
* Support for handling mods for different ingame skins for characters ([#41](https://github.com/Jorixon/JASM/issues/41)) ([be0947b](https://github.com/Jorixon/JASM/commit/be0947b9cad897da9c123633b0a14664f44793b2))


### Bug Fixes

* Character overview not showing multiple mods active warning when "Only show characters with mods" was enabled ([be0947b](https://github.com/Jorixon/JASM/commit/be0947b9cad897da9c123633b0a14664f44793b2))
* Crash when adding duplicate mod, and better handling of duplicate folder names ([a47fa80](https://github.com/Jorixon/JASM/commit/a47fa8021d94667fbfe557c23e037bf9d497e04b))
* Export progress ring not showing progress if exporting too many mods ([be0947b](https://github.com/Jorixon/JASM/commit/be0947b9cad897da9c123633b0a14664f44793b2))


### Tweaks

* Made the duplicate folder name checker a bit more robust ([be0947b](https://github.com/Jorixon/JASM/commit/be0947b9cad897da9c123633b0a14664f44793b2))
* Reduced number of releases retrieved from GitHub Api when checking for updates ([a47fa80](https://github.com/Jorixon/JASM/commit/a47fa8021d94667fbfe557c23e037bf9d497e04b))


### Miscellaneous

* Bundled 7zip with JASM ([#39](https://github.com/Jorixon/JASM/issues/39)) ([a47fa80](https://github.com/Jorixon/JASM/commit/a47fa8021d94667fbfe557c23e037bf9d497e04b))

## [1.3.0](https://github.com/Jorixon/JASM/compare/v1.2.0...v1.3.0) (2023-09-16)


### Features

* Drag and drop support in character overview ([#35](https://github.com/Jorixon/JASM/issues/35)) ([c443f08](https://github.com/Jorixon/JASM/commit/c443f08b61ce6f9b53e84c64d7c7d4bd7b3ad168))
* Mod Image now has a right click context menu with Paste/Copy/Clear options ([1964f3b](https://github.com/Jorixon/JASM/commit/1964f3b2fcc828d0a4a0afca2497a37ef0db8ec6))
* Possible to add a back key or forward key if it was missing from merged.ini ([46710a3](https://github.com/Jorixon/JASM/commit/46710a3fd13df1852e2168b4ef10c8d4660b3e34))
* Possible to set custom name for mods. ([#32](https://github.com/Jorixon/JASM/issues/32)) ([1964f3b](https://github.com/Jorixon/JASM/commit/1964f3b2fcc828d0a4a0afca2497a37ef0db8ec6))


### Bug Fixes

* Unsetting all keys for a character removes the key section row in JASM ([#30](https://github.com/Jorixon/JASM/issues/30)) ([46710a3](https://github.com/Jorixon/JASM/commit/46710a3fd13df1852e2168b4ef10c8d4660b3e34))


### Tweaks

* On the Delete mods confirmation popup, the Delete button is now the primary button. So pressing Enter will immediately delete the mods, while pressing space will toggle the Recycle checkbox ([c443f08](https://github.com/Jorixon/JASM/commit/c443f08b61ce6f9b53e84c64d7c7d4bd7b3ad168))


### Miscellaneous

* Added Weapons as its own character ([3c906cd](https://github.com/Jorixon/JASM/commit/3c906cdae2aa9e26ecff7279c332469141a0907f))
* Better error message for when "Run as administrator" property is set on 3DMigoto exe ([c443f08](https://github.com/Jorixon/JASM/commit/c443f08b61ce6f9b53e84c64d7c7d4bd7b3ad168))
* Delete key can be used to delete selected mods in ([c443f08](https://github.com/Jorixon/JASM/commit/c443f08b61ce6f9b53e84c64d7c7d4bd7b3ad168))
* The current path is now shown as a tooltip for Genshin- and 3DMigoto launch buttons ([c443f08](https://github.com/Jorixon/JASM/commit/c443f08b61ce6f9b53e84c64d7c7d4bd7b3ad168))

## [1.2.0](https://github.com/Jorixon/JASM/compare/v1.1.1...v1.2.0) (2023-09-11)


### Continuous Integration

* Better release pipeline ([abc3c1d](https://github.com/Jorixon/JASM/commit/abc3c1da409cb5fa885fe7e1dfefdf80398d9f44))
* Simple characters.json tests and automatic builds ([4bfa960](https://github.com/Jorixon/JASM/commit/4bfa9608610f19f01483a87a66e93384bca59707))


### Miscellaneous

* Added Freminet ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))
* Added Gamebanana shortcut to Character overview for easy access ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))
* Improved Startup screen text ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))


### Features

* Ability to customize merged.ini keys and add link to mod ([#22](https://github.com/Jorixon/JASM/issues/22)) ([c3485cd](https://github.com/Jorixon/JASM/commit/c3485cd562a901268835c1ef6600c63c23b7700b))
* Export Mods function to export all mods managed by JASM to a specified folder ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))
* Mod thumbnail that can be added to mod via drag and drop or file selector ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))
* Warning ' ! ' icon shown on Character overview when multiple mods are active for character ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))


### Bug Fixes

* Temporary folder cleanup on application exit ([0ff9ad1](https://github.com/Jorixon/JASM/commit/0ff9ad1339e8b8d2a198cb6148c0f6d99160670c))


### Tweaks

* Improved character search, especially for characters with longer names ([#19](https://github.com/Jorixon/JASM/issues/19)) ([00b7914](https://github.com/Jorixon/JASM/commit/00b79145c7db0b591229ec010235d3990eda533b))

## [1.1.1](https://github.com/Jorixon/JASM/compare/v1.1.0...v1.1.1) (2023-09-04)


### Bug Fixes

* Zhongli,Navia and Paimon,Yun Jin having duplicate ids ([#16](https://github.com/Jorixon/JASM/issues/16)) ([5740b05](https://github.com/Jorixon/JASM/commit/5740b05c1ec412b5500908b6028c6e876e9d360c))

## [1.1.0](https://github.com/Jorixon/JASM/compare/v1.0.0...v1.1.0) (2023-09-03)


### Features

* Added Paimon, Gliders and some characters from Fontaine. ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
* Added Paimon, Gliders and some characters from Fontaine. ([#13](https://github.com/Jorixon/JASM/issues/13)) ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
* Qol, when selected character for moving mods the move button will recieve focus ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
* Small badge shown when a new JASM release is available ([#10](https://github.com/Jorixon/JASM/issues/10)) ([69eb509](https://github.com/Jorixon/JASM/commit/69eb5098e36c121e248e7240fab423bcc223831a))


### Bug Fixes

* Better description of reorganize mods ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
* Closing JASM will now NOT close Migoto or Genshin if they were started trough it.... ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
* Crash when pressing enter without selecting a charater when moving mods. ([6234d01](https://github.com/Jorixon/JASM/commit/6234d01a8b5a8f53036b879b36b4b21168a7f9b6))
* On character details overview, flyout autmatically focuses on text box on open. ([8a1463e](https://github.com/Jorixon/JASM/commit/8a1463e625227d3afaf71588786d9b92e757e82f))
* please-release test ([fc740a2](https://github.com/Jorixon/JASM/commit/fc740a24886397956e90e199a8ac32544d886e72))
* release pleasev2 ([8a0f08b](https://github.com/Jorixon/JASM/commit/8a0f08bbc80b66ae89d6fb14d6d4e999cfb779e5))
* Removed unecesery code ([d6a68c4](https://github.com/Jorixon/JASM/commit/d6a68c4ada8e8145f3f8f81130afd318a3880277))
* test ([af170ef](https://github.com/Jorixon/JASM/commit/af170ef23e63094550d87baa2b3b4332729523b5))
* That some mod names had an underscore shown  with their name (_ModName) when enabled. ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
* Typo ([ff0edd9](https://github.com/Jorixon/JASM/commit/ff0edd9c858d5757378dd5b5bd5815ec597395c8))
* Typo ([b88fa95](https://github.com/Jorixon/JASM/commit/b88fa95cf70daa14810f9e5034596da37d0aa7d8))
* Typo ([403d269](https://github.com/Jorixon/JASM/commit/403d26960c910624911d9ae8202e92724974582e))
* When navigating to a charcter detailed overview focus is set on grid and not the back button ([b6ceb06](https://github.com/Jorixon/JASM/commit/b6ceb06b93148724c28dccc559d25c84a5dd4e51))
