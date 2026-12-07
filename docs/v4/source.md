@en # Source
@zh # 素材

@en ## Source Configuration
@zh ## 素材属性

@en ![Configuration](/img/v4/source/configuration.png)
@zh ![Configuration](/img/v4/source/configuration_zh-CN.png)

@en ### Select source from
@zh ### 选择素材来源

@en `Allows selecting a media file or a track event chosen to be used.`
@zh `允许选择要使用的媒体文件或轨道事件。`

::: info {.italic-list}
@en * You must have a track event selected before you run the script.
@zh * 在运行脚本之前，你必须选择一个轨道事件。
@en * You can also choose a media file that has the visual ready to go for you when you browse.
@zh * 你还可以选择或浏览一个早已准备好了画面的媒体文件。
@en * You can select a video clip and audio clip separately, and the script will combine them to generate.
@zh * 你可以分别选择视频剪辑和音频剪辑，脚本会将它们组合起来一起生成。
@en * You can also drag and import clips to be used in Otomad Helper.
@zh * 你还可以拖动并导入剪辑以在Otomad Helper中使用。
:::

@en ### Start and End Time
@zh ### 起始和终止时间

@en _Trim the start time and end time of the clip used._
@zh _使用开始时间和结束时间来修剪剪辑。_

@en ### Generate at
@zh ### 设定生成开始位置

@en `Controls where the MIDI can be generated.`
@zh `控制要生成MIDI的位置。`

@en * **Project Start**
@zh * **项目开始处**
@en   * Generates the MIDI at the Start.
@zh   * 在开始时生成MIDI。
@en * **Cursor**
@zh * **光标处**
@en   * Generates the MIDI at the Cursor Position.
@zh   * 在光标位置生成MIDI。
@en * **Custom**
@zh * **自定义**
@en   * Generates the MIDI at any Time Position chosen.
@zh   * 在所选的任何时间位置生成MIDI。

@en ### Below Top Adjustment Tracks
@zh ### 生成在顶层调整轨道的下方

@en * Places the Generated Tracks below the Adjustment Tracks.
@zh * 将生成的轨道放置在调整轨道的下方。

::: warning
@en *This is available in Vegas Pro 19 and up.*
@zh *此功能仅在Vegas Pro 19及更高版本中可用。*
:::

@en ### Remove track events assigned as source material after the generation completes
@zh ### 生成完成后移除作为源素材的轨道事件

@en * Deletes the original source clip after the MIDI has been generated.
@zh * 生成MIDI后删除源剪辑。

@en ### Select all generated events after the generation completes
@zh ### 生成完成后选中生成的所有事件

@en * Selects all events generated after the MIDI has been generated.
@zh * MIDI生成后选中生成的所有事件。

@en ### Move the Cursor to
@zh ### 生成完成后将光标移动到

@en _Positions the cursor to a specified location in the timeline._
@zh _将光标定位到时间线中的指定位置。_

@en * **Original Position**
@zh * **原位置**
@en   * Retains the timeline cursor in the original position before you ran the script.
@zh   * 将时间线光标保留在运行脚本之前的原始位置。
@en * **Where Generate at**
@zh * **生成开始位置**
@en   * Moves the cursor to [the start of the MIDI file](#generate-at).
@zh   * 将光标移动到[MIDI文件的开头](#generate-at)。
@en * **Before the First Event**
@zh * **第一个事件之前**
@en   * Moves the cursor to before the first generated event in the timeline.
@zh   * 将光标移动到时间线中第一个生成的事件之前。
@en * **After the Last Event**
@zh * **最后一个事件之后**
@en   * Moves the cursor to after the last generated event in the timeline.
@zh   * 将光标移动到时间线中最后一个生成的事件之后。

@en ### Grouping Tracks
@zh ### 轨道组

@en _Creates groups for the tracks._
@zh _为轨道创建分组。_

@en * **Ungrouped**
@zh * **不分组**
@en   * Disables track grouping.
@zh   * 禁用轨道组。
@en * **Group by MIDI track**
@zh * **按MIDI音轨分组**
@en   * Groups tracks based on the MIDI track used and uses the MIDI track name.
@zh   * 根据使用的MIDI音轨对轨道进行分组并使用MIDI音轨名称。
@en * **Group by task session**
@zh * **按任务会话分组**
@en   * Creates a new group whenever a new generation is completed.
@zh   * 每当生成完成时就会创建一个新分组。

---

@en - **Collapse track groups by default**
@zh - **默认情况下折叠轨道组**
@en   * Collapses the track group list
@zh   * 折叠轨道组列表。
@en - **Reuse groups that have the same nonempty name**
@zh - **重用非空同名轨道组**
@en   * The generation of newly added tracks to be added to existing track groups with the same name.
@zh   * 生成时新添加的轨道，将添加到具有相同名称的现有轨道组中。

@en ### Audio Bus Track
@zh ### 音频总线轨道

@en _Routes audio tracks to audio buses (Mixing Console)._
@zh _将音轨路由到音频总线（混音控制台）。_

@en * **Unrouted**
@zh * **不路由**
@en   * Disables routing to audio buses.
@zh   * 禁用路由到音频总线。
@en * **Route by MIDI track**
@zh * **按MIDI音轨路由**
@en   * Routes the audio track to the same bus based on the MIDI track used.
@zh   * 根据使用的MIDI轨道将音轨路由到同一总线。
@en * **Route by task session**
@zh * **按任务会话路由**
@en   * Creates and routes the audio track to a new bus whenever a new generation is completed.
@zh   * 每当生成完成时就会路由音轨到新建总线。

::: danger
@en There is a bug. If you find that you cannot render the project properly when using audio bus track feature, please click the link below to fix it now.
@zh 目前存在错误。如果你在使用音频总线轨道功能时发现无法正常渲染项目，请立即点击下方链接以修复。

@en [How to Fix](./faq.md#audio-bus-track-bug-caused-by-vegas-pro){.vp-external-link-icon}
@zh [如何修复](./faq.md#audio-bus-track-bug-caused-by-vegas-pro){.vp-external-link-icon}
:::

---

@en - **Reuse audio bus tracks that have the same nonempty name**
@zh - **重用非空同名音频总线轨道**
@en   * The generation of newly added tracks to be added to existing audio buses with the same name
@zh   * 生成时新添加的轨道，将添加到具有相同音频总线的现有轨道组中。

@en ## Multisource Combination
@zh ## 多素材梳子

@en ![Multisource Comb](/img/v4/source/comb.png)
@zh ![Multisource Comb](/img/v4/source/comb_zh-CN.png)

@en ### **Picker**
@zh ### 挑取器

::: important
@en *The picker now handles how the sources are used instead of selecting which option you wanna use in the organizer settings.*
@zh *挑取器现在处理如何选用素材，而不是在组织器设置中选择要使用的选项。*
:::

@en #### Off
@zh #### 关

@en _Disables the multisource features._
@zh _禁用多素材功能。_

@en #### Mystery Box
@zh #### 素材盲盒

@en _Automatically picks from a long source in unpredictable ways._
@zh _以不可预测的方式自动从多个选定素材中选挑选。_

@en * Enhanced Selection (based on audio feature analysis)
@zh * 强化选择（基于音频特征分析）
@en   * Analyzes the audio to find flat pitch regions and drum regions to select the randomly picked sources.
@zh   * 分析音频以找到平直音高区域以及鼓声区域，从而选用随机挑取的素材。
@en * Lotion Bath Tactics [（ローション風呂戦法）]{lang=ja}
@zh * 润肤浴战法[（ローション風呂戦法）]{lang=ja}
@en   * Forces the source to sequentially change at your specified duration.
@zh   * 强制素材在指定的持续时间内顺序更改。

@en * First selection as first picked <Badge type="warning">Unavailable</Badge>
@zh * 挑取首项沿用选区首项 <Badge type="warning">暂不可用</Badge>
@en   * Uses the first source in the selected events as the first one used.
@zh   * 将所选事件中的第一个素材用作第一个选用的素材。

@en #### Source Syncopator
@zh #### 踩点

@en _Applies sources in a patterned, musical way._
@zh _以音乐的方式应用素材。_

@en **Order**
@zh **次序**
@en - Sequential
@zh - 顺序
@en   - Uses clips in the order they were selected.
@zh   - 按所选顺序使用剪辑。
@en - Reversed
@zh - 逆序
@en   - Uses clips in reverse order.
@zh   - 以相反的顺序使用剪辑。
@en - Shuffled
@zh - 乱序
@en   - Shuffles the order of the generation.
@zh   - 以打乱的顺序生成。

@en **Affix as Pitch**
@zh **词缀表示音高**
@en - Off
@zh - 关
@en   - Disables affix as pitch.
@zh   - 禁用词缀表示音高。
@en - Prefix
@zh - 前缀
@en   - Uses any and all events with the key note as the prefix to be used as the source for notes with that note in the MIDI.<br /> (e.g. `C5 - Track Event Name`)
@zh   - 使用任何所有以音名为前缀的剪辑作为MIDI中具有该音符的素材。<br />（例如：`C5 - 轨道事件名`）
@en - Suffix
@zh - 后缀
@en   - Uses any and all events with the key note as the suffix to be used as the source for notes with that note in the MIDI.<br /> (e.g. `Track Event Name - C5`)
@zh   - 使用任何所有以音名为后缀的剪辑作为MIDI中具有该音符的素材。<br />（例如：`轨道事件名 - C5`）

@en * First selection as first picked <Badge type="warning">Unavailable</Badge>
@zh * 挑取首项沿用选区首项 <Badge type="warning">暂不可用</Badge>
@en   * Uses the first source in the selected events as the first one used.
@zh   * 将所选事件中的第一个素材用作第一个选用的素材。

---

@en ### Organizer
@zh ### 组织器

@en #### Mystery Box
@zh #### 素材盲盒

@en _Automatically picks from a long source in unpredictable ways._
@zh _以不可预测的方式自动从多个选定素材中选挑选。_

@en * Make each track different
@zh * 使每条音轨不同
@en   * Each track will generate with a different clip.
@zh   * 各音轨会使用一个不同的剪辑来生成。
@en * Switch once per marker
@zh * 每处标记切换一次
@en   * Changes the source when a MIDI marker is reached.
@zh   * 到达MIDI标记时更换素材。
@en * Switch once per bar or beat
@zh * 每小节或每拍切换一次
@en   * Changes the source when a beat or bar has passed.
@zh   * 通过拍或小节时更换素材。

@en #### Source Syncopator
@zh #### 踩点

@en _Applies sources in a patterned, musical way._
@zh _以音乐的方式应用素材。_

@en * Repetitions per clip
@zh * 每段重复次数
@en   * Specifies the amount of times a source can be used before switching to the next clip.
@zh   * 指定在切换到下一个剪辑之前可以使用素材的次数。
@en * Total repetition rounds
@zh * 每轮重复总数
@en   * Specifies the amount of times to loop.
@zh   * 指定循环的次数。
@en ::: info
@en Setting to 0 loops infinitely.
@zh 设为0表示可以无限循环。
@en :::
@en * Apply visual effects by rounds
@zh * 按轮次应用视觉效果
@en   * Applies video effects in cycles rather than every clip.
@zh   * 按周期而不是各剪辑应用视频视觉效果。
@en * Accumulate overtones of chords separately
@zh * 对和弦的泛音列独立累加
@en   * Makes use of multiple sources when a chord is generated.
@zh   * 生成和弦时使用多个素材。
@en * Sustain source at same pitch [^1]
@zh * 相同音高时保持素材 [^1]
@en   * Uses the same source for the next note with the same pitch.
@zh   * 下一个音高相同的音符将使用相同的素材。
@en * Pitch cache capacity [^1]
@zh * 音高缓存容量 [^1]
@en   * Specifies the amount of times it will repeat the source.
@zh   * 指定它将重用素材的数量
::: important
@en Disables repetitions per clip.
@zh 将禁用每段重复次数。
:::

@en [^1]: Available only with the [*Source Syncopator picker*](#source-syncopator) or [*Enhanced Selection*](#mystery-box).
@zh [^1]: 仅[*踩点挑取器*](#source-syncopator)和[*强化选择*](#mystery-box)下可用。

@en #### Source Orchestra
@zh #### 素材乐团

@en _Assigns source clips to MIDI tracks, like assigning instruments to an orchestra._
@zh _将素材剪辑分配给MIDI音轨，就像将乐器分配给管弦乐队一样。_

@en * Allow reuse
@zh * 允许重用
@en   * Allows the same clips to be used across different MIDI tracks multiple tracks.
@zh   * 允许在不同的MIDI多轨道中使用相同的剪辑。

@en #### Shupelunker Tactics [（シュペランカー戦法）]{lang=ja}
@zh #### 原音系战法[（シュペランカー戦法）]{lang=ja}

@en _Assigns source clips that have the same pitch to the melody, without tuning._
@zh _将具有相同音高的素材片段分配给旋律，而不进行调音。_

::: tip
@en *To achieve the original _Shupelunker Tactics_, please only check `Octaves` in the [`Unallocated area filling`](#unallocated-area-filling) setting, leaving others unchecked; And set the [`Tuning method`](./audio.md#tuning-methods) to `No Tuning` in the [`Audio`](./audio.md) tab.*
@zh *要实现原汁原味的_原音系战法_，请仅勾选 [`未分配区域填充`](#unallocated-area-filling) 中的 `八度`，其它不要勾选；然后转到 [`音频`](./audio.md) 选项卡，并将 [`调音方法`](./audio.md#tuning-methods) 设为 `不调音`。*
:::

@en ##### Unallocated area filling
@zh ##### 未分配区域填充
@en - Octaves
@zh - 八度
@en   - Fills missing notes with event clips that have higher or lower octaves. (Highest Priority)
@zh    - 使用最邻近高或低八度的剪辑来填充音符。（最高优先级）
@en - Fill Up
@zh - 向上填充
@en    - Fills missing higher notes with event clips that have lower notes, but makes the lowest key clips filled exclusively with higher event clips.
@zh    - 使用邻近的低音来填充缺失的更高音部分，除了最低音部分由其最邻近的高音填充。
@en - Fill Down
@zh - 向下填充
@en    - Fills missing lower notes with event clips that have higher notes, but makes the highest key clips filled exclusively with lower event clips.
@zh    - 使用邻近的高音来填充缺失的更低音部分，除了最高音部分由其最邻近的低音填充。
@en - Default full coverage
@zh - 缺省兜底
@en    - Fills remaining notes with a event clip (Lowest Priority)
@zh    - 使用一段剪辑来覆盖剩余所有空缺的区域。（最低优先级）

::: important
@en *These settings are sorted based on priority.*
@zh *这些设置根据优先级进行排序。*
:::

@en ##### Offset
@zh ##### 偏移
@en - Offsets the clips corresponding to the keys as a whole.
@zh - 整体偏移音调所对应的剪辑。

@en ##### Exclusive Track <Badge type="warning">Unavailable</Badge>
@zh ##### 独占轨道 <Badge type="warning">暂不可用</Badge>
@en Ensure that each clip of the source remains in the same position.
@zh 确保素材中各剪辑均保持同一位置。

@en #### Tartar Tactics [（韃靼戦法）]{lang=ja}
@zh #### 鞑靼战法[（韃靼戦法）]{lang=ja}

@en _Assigns source clips to the beat by chopping and synchronizing them, without tuning._
@zh _通过剪辑和同步将素材剪辑匹配到节奏，而不进行调音。_

@en ##### Allow reuse
@zh ##### 允许重用
@en * Reuses clips if the number of pitched clips is less than the number of keys used.
@zh * 如果剪辑的数量小于使用的钢琴键数量，则重复使用片段。
@en ##### Exclusive Track <Badge type="warning">Unavailable</Badge>
@zh ##### 独占轨道 <Badge type="warning">暂不可用</Badge>
@en Ensure that each clip of the source remains in the same position.
@zh 确保素材中各剪辑均保持同一位置。

@en #### Consonant Time <Badge type="warning">Unavailable</Badge>
@zh #### 辅音时间 <Badge type="warning">暂不可用</Badge>

@en _To prevent consonants from being stretched or delayed, you can separate the consonant and vowel parts of the same audio or video source so that special optimization can be applied to the consonant part of the source._
@zh _为防止辅音被拉伸或延迟，可以将同一音视频素材的辅音与元音部分分割开，以便于为素材的辅音部分应用特殊优化。_
@en _If at least two audio or video clips are selected, the first clip is considered the initial consonant part, the second clip is considered the vowel part, and the third segment (if any) is considered the final consonant part._
@zh _若至少选中两段音频剪辑或视频剪辑，则第一段被视为首辅音部分，第二段被视为元音部分，第三段（如果有）被视为尾辅音部分。_

@en > *COMING SOON (patience)*
@zh > *即将到来（要有耐心）*
