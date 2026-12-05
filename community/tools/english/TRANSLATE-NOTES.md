# Translating community plant text (Chinese -> English) for PvZ Fusion

`batches/batch-<N>.json` is a JSON array of Chinese strings: plant and zombie names, almanac descriptions and buff texts from
community plant mods. Write `batches/en-<N>.json`: a JSON object (UTF-8) whose keys are the original strings, copied exactly,
and whose values are the English translation. Every string in the batch must appear as a key.

## Must stay exactly as in the original (the checker rejects the translation otherwise)
- Rich-text tags: `<color=#3D1400>`, `<color=red>`, `</color>`, `<b>`, `<size=...>` and so on. Same tags, same count; translate only
  the text between them.
- Line breaks (`\n`): same number. Keep blank lines where the original has them.
- Every number, including IDs in parentheses such as `(1651)` and values like `0.05`, `8000`, `3`. Write them as digits, the same
  values. Don't add numbers that aren't in the original (write "two", not "2", if you must add a count).
- `{...}` placeholders.
- Circled list markers like `①②③`: keep them as they are.
- No Chinese characters left in the value. Chinese punctuation becomes English punctuation (`：` -> `: `, `，` -> `, `,
  `。` -> `.`, `（）` -> `()`).

## Style
- Plant and zombie names: short, PvZ-style English, Title Case: 豌豆射手 Peashooter, 樱桃炸弹 Cherry Bomb, 坚果 Wall-nut,
  高坚果 Tall-nut, 大嘴花 Chomper, 魅惑菇 Hypno-shroom, 寒冰射手 Snow Pea, 机枪射手 Gatling Pea, 双发射手 Repeater,
  卷心菜投手 Cabbage-pult, 西瓜投手 Melon-pult, 冰西瓜 Winter Melon, 玉米投手 Kernel-pult, 火爆辣椒 Jalapeno, 毁灭菇 Doom-shroom,
  寒冰菇 Ice-shroom, 大喷菇 Fume-shroom, 小喷菇 Puff-shroom, 胆小菇 Scaredy-shroom, 杨桃 Starfruit, 仙人掌 Cactus,
  香蒲 Cattail, 窝瓜 Squash, 南瓜头 Pumpkin, 向日葵 Sunflower, 阳光菇 Sun-shroom, 大蒜 Garlic, 磁力菇 Magnet-shroom,
  地刺 Spikeweed, 三线射手 Threepeater, 裂荚射手 Split Pea, 树桩 Torchwood, 加特林 Gatling, 狙击 Sniper, 僵尸 Zombie.
  Prefixes: 究极 Ultimate, 超级 Super, 终极 Ultimate, 黑曜石 Obsidian, 寒冰 Ice/Frozen, 火焰/烈焰 Fire/Blaze, 毁灭 Doom,
  核能/核 Nuclear, 魅惑 Hypno, 阳光 Sun, 暗影 Shadow, 黄金/金 Gold, 钻石 Diamond, 机械 Mech, 传送门 Portal.
- Almanac text: natural, concise English a player understands. Keep the structure (labels such as 作者 Author, 韧性 Toughness,
  伤害 Damage, 特点 Features, 融合配方 Fusion recipe, 词条 Buff).
- Game terms: 词条 buff, 旅行 Travel (the mode), 融合 fusion, 图鉴 almanac, 啃食 eat, 碾压 crush, 魅惑 hypnotize, 秒杀 instantly kill.
- Keep author names as they are written in Latin letters; romanize Chinese author names in pinyin.

## Process
1. Read the batch with the Read tool. Write `en-<N>.json` with the Write tool as valid JSON (escape `"` and `\` and write line breaks
   as `\n`).
2. Run `python -I -X utf8 community/tools/english/translate.py check` and fix every line it reports for your batch.
   Repeat until your batch shows no problems. Only edit your own `en-<N>.json`.
3. Don't run anything else, don't download anything.

Final answer: `batch <N>: <valid>/<total> valid`.
