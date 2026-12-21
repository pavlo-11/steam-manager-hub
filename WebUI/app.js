(() => {
  const I18N = {
    russian: {
      brandSub: 'STEAM MANAGER',
      navWorkspace: 'РАЗДЕЛЫ',
      navLibrary: 'Библиотека',
      navAchievements: 'Достижения',
      navChains: 'Цепочки планов',
      navGameTime: 'Игровое время',
      gameTimeDevTitle: 'В разработке',
      gameTimeTitle: 'Игровое время', gameTimeWaitingSteam: 'Проверяем Steam…',
      gameTimeSingleLimit: 'Одна активная игра', gameTimeActive: 'Активная сессия',
      gameTimeAdd: 'Добавить игры', gameTimeStopAll: 'Остановить все', gameTimeSessions: 'Игровые сессии',
      steamRecoveryStop: 'Завершить обнаруженные сессии SMH',
      gameTimeTray: 'Свернуть в трей', gameTimeQueuedCount: 'В очереди', gameTimeGroupTime: 'Время группы', gameTimeSumTime: 'Сумма по играм',
      gameTimeSortOrder: 'По порядку запуска', gameTimeSortRemaining: 'По оставшемуся времени', gameTimeSortElapsed: 'По времени сессии',
      gameTimeStopSelected: 'Остановить выбранные', gameTimeChangeGoal: 'Изменить цель', gameTimeExtend: 'Добавить время', gameTimeApply: 'Применить',
      gameTimeEstimatedRemaining: 'Расчётное оставшееся время', gameTimeNoMatches: 'Сессии не найдены',
      gameTimePresetLoad: 'Выбрать набор', gameTimePresetDelete: 'Удалить набор', gameTimePresetSave: 'Сохранить набор',
      gameTimePresetName: 'Название набора', gameTimeNoPreset: 'Сохранённые наборы', gameTimeRetry: 'Запустить снова',
      gameTimeRetryErrors: 'Повторить ошибочные', gameTimeShort12Hours: '12ч', gameTimeShort24Hours: '24ч',
      gameTimeActiveCount: 'Активные игры', gameTimeOverallElapsed: 'Общее время сессии', gameTimeCompletedCount: 'Завершено за запуск',
      gameTimeAddTitle: 'Добавить игры', gameTimeSortName: 'По названию', gameTimeSortPlaytime: 'По игровому времени',
      gameTimeSelected: 'Выбрано:', gameTimeCommonSettings: 'Параметры выбранных игр', gameTimeCommonHint: 'Общие для этого запуска',
      gameTimeByTime: 'По времени', gameTimeUntilGoal: 'До цели', gameTimeStartSelected: 'Запустить выбранные',
      gameTimeStopping: 'Останавливается…', gameTimeStarting: 'Запускается…', gameTimeRunning: 'Активна', gameTimeAlreadyActive: 'Уже активна',
      gameTimeIndividual: 'Индивидуально', gameTimeUseCommon: 'Общие параметры', gameTimePerGame: 'Для этой игры', gameTimeTargetMode: 'Цель Steam',
      gameTimeShort1Hour: '1ч', gameTimeShort3Hours: '3ч', gameTimeShort8Hours: '8ч',
      gameTimeNew: 'Новая сессия', gameTimeChoose: 'Выбрать игру из библиотеки',
      gameTimeSearch: 'Поиск по названию или AppID', gameTimeNoGames: 'Нет доступных игр в библиотеке.',
      gameTimePickerHint: 'Показаны первые 100 игр. Используйте поиск, чтобы найти остальные.',
      gameTimeDuration: 'Продолжительность сессии', gameTime1Hour: '1 час', gameTime3Hours: '3 часа',
      gameTime8Hours: '8 часов', gameTimeCustom: 'Своё время', gameTimeUnlimited: 'Без ограничений',
      gameTimeCustomMinutes: 'Минуты', gameTimeTarget: 'Цель общего времени Steam (необязательно)',
      gameTimeTargetPlaceholder: 'Например, 100 часов',
      gameTimeTargetNote: 'Цель рассчитывается от последнего подтверждённого времени Steam. Обновление часов Steam может запаздывать.',
      gameTimeStart: 'Запустить сессию', gameTimeStop: 'Остановить сессию',
      gameTimeEmpty: 'Нет активных сессий. Выберите игру, чтобы начать.',
      gameTimeSteamTotal: 'Подтверждённое Steam время', gameTimeSteamUnavailable: 'Подтверждённое время недоступно',
      gameTimeSessionElapsed: 'Локальное время сессии', gameTimeRemaining: 'До автоостановки',
      gameTimeSessionUnlimited: 'Без ограничения', gameTimeSteamLag: 'Последние данные Steam; их обновление может запаздывать.',
      gameTimeCached: 'кэш библиотеки SMH',
      gameTimeSteamOffline: 'Steam не подключён. Запустите клиент и войдите в аккаунт.',
      gameTimeSteamOnline: 'Steam подключён', gameTimeNoPlaytime: 'Время Steam пока не загружено',
      gameTimeBusy: 'Запуск сессии…', gameTimeSelectFirst: 'Выберите игру из списка.',
      navSettings: 'Настройки',
      navFaq: 'Справка',
      libTitle: 'Библиотека игр',
      libSubtitle: 'Выберите игру — она откроется в отдельном окне достижений',
      bulkTitle: 'Массовая обработка',
      bulkSelectGame: 'В очередь',
      bulkSelectionCount: 'Выбрано игр: {count}',
      bulkSelectAll: 'Выбрать все',
      bulkClearSelection: 'Снять выбор',
      bulkWarning: 'Массовые операции выполняются последовательно. Для каждой игры сохраняются ID открытых достижений без исходных дат.',
      bulkUnlock: 'Открыть все закрытые достижения',
      bulkReset: 'Сбросить достижения выбранных игр',
      bulkProgressTitle: 'Ход массовой обработки',
      bulkSucceeded: 'успешно',
      bulkSkipped: 'пропущено',
      bulkErrors: 'ошибки',
      bulkStatsUnavailable: 'нет статистики',
      bulkSaveFailed: 'не сохранено',
      bulkRemaining: 'осталось',
      bulkPause: 'Пауза',
      bulkResume: 'Продолжить',
      bulkStop: 'Остановить очередь',
      bulkSaveReport: 'Сохранить отчёт JSON',
      bulkAck: 'Я ознакомился с предупреждением и понимаю возможные последствия.',
      bulkDisclaimer: 'В отдельных играх могут действовать собственные системы защиты, серверные проверки и правила разработчиков. Также сторонние сервисы статистики достижений могут ограничивать участие в рейтингах.\n\nИспользуйте функцию осознанно. SMH не гарантирует отсутствие санкций со стороны Valve или разработчиков игр.',
      bulkNotificationTip: 'Рекомендация: отключите уведомления о получении достижений в Steam перед массовой обработкой.',
      bulkNotificationHowTo: 'Как это сделать',
      asfTitle: 'Фарм карточек',
      farmSettings: 'Настройки ASF',
      farmClose: 'Закрыть',
      farmDiagnostics: 'Диагностика ASF',
      farmOpenDiagnostics: 'Открыть диагностику',
      farmStart: 'Начать фарминг',
      farmCancel: 'Отмена',
      farmRetry: 'Повторить',
      farmSetup: 'Настроить бота',
      farmSignIn: 'Подтвердить вход',
      farmSteamOffline: 'Steam не подключён',
      farmAsfOff: 'ASF выключен',
      farmAsfStarting: 'ASF запускается…',
      farmAsfReady: 'ASF готов к работе',
      farmAsfChecking: 'Проверяем состояние ASF…',
      farmAsfError: 'Не удалось выполнить действие ASF. Закройте другие процессы SMH и повторите попытку.',
      farmAsfUnavailable: 'Нет связи с ASF',
      farmSteamRequired: 'Откройте Steam и войдите в аккаунт',
      farmSavingRequired: 'Сохраните изменения в настройках ASF',
      farmSetupRequired: 'Требуется настройка бота ASF',
      farmAuthRequired: 'ASF подключён · подтвердите вход в Steam',
      farmSigningIn: 'ASF подключается к Steam…',
      farmWorking: 'Команда выполняется…',
      farmConfirmSwitch: 'Подтвердите переключение',
      farmHoursShort: '{0} ч.',
      farmEstimateShort: '~{0} мин.',
      farmEstimateHours: '~{0} ч. {1} мин.',
      farmCardsLeft: 'Осталось карточек',
      farmElapsed: 'Время фарма',
      farmSinceObserved: 'С момента обнаружения в SMH',
      farmActiveGames: 'Игр в процессе',
      farmEstimate: 'До конца очереди',
      farmEstimateHint: 'Оценка ASF',
      farmQueue: 'Очередь игр',
      farmAll: 'Все',
      farmInProgress: 'В процессе',
      farmWaiting: 'В ожидании',
      farmUnavailable: 'Данные очереди пока недоступны. Проверьте подключение бота к Steam.',
      farmNoGames: 'В этой категории нет игр.',
      farmConnected: 'Steam подключён',
      farmActive: 'Фарм активен',
      farmPaused: 'На паузе',
      farmCardsCount: 'Карточек осталось: {0}',
      farmGamesCount: 'Игр: {0}',
      farmPlaytime: 'Время игры в Steam: {0} ч.',
      asfIntro: 'Настройте ASF один раз, затем запускайте его и управляйте ботом отсюда.',
      asfStepConnect: 'Подключение', asfStepConnectHelp: 'Технические параметры заполнены автоматически. Укажите имя бота и сохраните настройки.',
      asfTechnical: 'Дополнительные настройки ASF', asfFarmTitle: 'Выберите режим',
      asfFarmHelp: 'Одновременно работает только одна задача. При переключении SMH завершит текущую операцию.',
      asfGuideTitle: 'Первый запуск: короткий гид',
      asfGuideStep1: 'ASF поставляется рядом с SMH. Проверьте путь к ArchiSteamFarm.exe и IPC-адрес, включите и сохраните ASF IPC.',
      asfGuideStep2: 'Введите имя бота и сохраните настройки, проверьте подключение, затем создайте бота ниже.',
      asfGuideStep3: 'Enter the login and password for the Steam account shown in SMH. ASF encrypts the password; SMH does not save it.',
      asfGuideStep4: 'Подтвердите аккаунт и создание. ASF перезапустится, загрузит конфигурацию и начнёт вход.',
      asfGuideStep5: 'Если потребуется Steam Guard или 2FA, передайте одноразовый код в поле ниже. Затем управляйте фармом здесь.',
      asfGuideNote: 'Steam Guard может потребоваться при первом входе бота; следуйте запросам самого ASF.',
      asfOpenGenerator: 'Открыть официальный генератор конфигурации ASF',
      asfCreateTitle: 'Создать бота в SMH',
      asfBotSetup: 'Бот и вход в Steam',
      asfCreateHelp: 'Укажите данные именно того аккаунта, который показан выше. Пароль будет передан ASF для шифрования и не сохранится в SMH.',
      asfSteamLogin: 'Логин Steam', asfSteamPassword: 'Пароль Steam',
      asfSameAccount: 'Подтверждаю, что данные относятся к показанному аккаунту Steam.',
      asfCreateButton: 'Создать и подключить бота',
      asfRestartNote: 'Для загрузки новой конфигурации ASF перезапустится; другие боты этого процесса тоже временно отключатся.',
      asfCodeType: 'Тип кода', asfSteamGuard: 'Steam Guard', asfTwoFactor: 'Мобильный код 2FA',
      asfCode: 'Код подтверждения', asfSubmitCode: 'Передать код ASF',
      asfCreateConfirm: 'Сохранить конфигурацию нового бота с выключенным автозапуском?',
      asfEditCredentials: 'Изменить данные входа Steam',
      asfUpdateConfirm: 'Обновить логин и пароль Steam для привязанного бота?',
      asfUpdateButton: 'Сохранить данные входа',
      sidebarResize: 'Изменить ширину бокового меню', schedulerResize: 'Изменить ширину боковой панели',
      navAsf: 'Фарм карточек', asfAccountHeading: 'Аккаунт', asfFarmHeading: 'Фарм', asfHelpLink: 'Фарм карточек · ASF IPC',
      asfSwitch: 'Переключиться', asfConfirmStopProcess: 'Завершить процесс ASF, запущенный из SMH? Все его боты остановятся.',
      asfConfirmBotAction: 'Выполнить команду «{action}» для аккаунта {account}?',
      refreshGameStatsConfirm: 'Получить актуальный статус достижений? При включённой интеграции SMH может остановить привязанного бота ASF.',
      asfSwitchToFarm: 'SMH использует игровую сессию Steam. Для запуска фарма карточек необходимо завершить текущую сессию SMH. Продолжить?',
      asfCloseGameWindows: 'SMH использует игровую сессию Steam. Чтобы начать фарм, SMH закроет окна достижений, которые Steam отслеживает как запущенную игру. Остальные окна останутся открытыми. Продолжить?',
      asfAccountLabel: 'Аккаунт Steam', asfExecutableLabel: 'Исполняемый файл ASF',
      asfExecutablePlaceholder: 'Путь к ArchiSteamFarm.exe', asfBrowse: 'Обзор',
      asfAddressLabel: 'Адрес IPC', asfPasswordLabel: 'Пароль IPC',
      asfPasswordPlaceholder: 'Пустое поле оставляет сохранённый пароль', asfBotLabel: 'Имя бота ASF',
      asfEnabledLabel: 'Использовать ASF IPC', asfLeaveRunningLabel: 'Оставлять ASF работать после закрытия SMH',
      asfSave: 'Сохранить', asfCheck: 'Проверить подключение',
      asfProcessHelp: '«Запустить ASF» запускает отдельный процесс программы. Кнопка «Запустить» ниже подключает именно Steam-бота. При запуске ASF из SMH его консоль скрыта.',
      asfStartProcess: 'Запустить ASF', asfStopProcess: 'Завершить ASF',
      asfStageProcess: 'Запуск процесса ASF', asfStageCore: 'Инициализация процесса ASF',
      asfStageGlobalDatabaseAndServices: 'Инициализация базы данных и сервисов',
      asfStagePlugins: 'Загрузка плагинов ASF', asfStageWaitingForIpc: 'Ожидание готовности IPC',
      asfInitialSetupHelp: 'Первоначальная настройка ASF может занять несколько минут. Программа автоматически продолжит работу после завершения инициализации.',
      asfQueuedCreate: 'Запрос создания бота сохранён в памяти. Он будет передан один раз после готовности IPC; повторно нажимать не нужно.',
      asfStoppedBeforeIpc: 'ASF завершился до готовности IPC. Данные формы остались на экране.',
      asfConfirmStopDuringInit: 'IPC ещё не готов. SMH сначала попробует штатно остановить ASF, а если это невозможно — завершит только собственный процесс. Принудительная остановка может прервать запись базы данных. Продолжить?',
      asfBotStart: 'Запустить бота', asfBotResume: 'Продолжить фарм', asfBotPause: 'Пауза',
      asfBotStop: 'Остановить бота', asfAdvanced: 'Привязки и восстановление',
      bulkNotificationStep1: 'В Steam откройте «Настройки» → «Уведомления».',
      bulkNotificationStep2: 'Отключите всплывающее уведомление и звук для получения достижения.',
      bulkNotificationNote: 'Названия и расположение параметров могут отличаться в версии клиента.',
      bulkConfirmCount: 'Будут обработаны выбранные игры: {count}.',
      bulkConfirmUnlockTitle: 'Подтверждение массовой разблокировки',
      bulkConfirmResetTitle: 'Подтверждение массового сброса',
      bulkOperationUnlock: 'Массовая разблокировка',
      bulkOperationReset: 'Массовый сброс',
      bulkStatusIdle: 'Не запущено',
      bulkStatusRunning: 'Выполняется',
      bulkStatusPausing: 'Завершает текущую игру',
      bulkStatusPaused: 'На паузе',
      bulkStatusStopped: 'Остановлено',
      bulkStatusCompleted: 'Завершено',
      bulkWorkerStarting: 'Запуск очереди…',
      bulkWorkerConnecting: 'Подключение к Steamworks…',
      bulkWorkerStartingWorker: 'Запуск окна SMH для этой игры…',
      bulkWorkerWorkerRunning: 'Окно SMH обрабатывает игру…',
      bulkWorkerRequestingStats: 'Ожидание статистики Steam…',
      bulkWorkerCreatingBackup: 'Создание резервной копии…',
      bulkWorkerUnlockingAchievements: 'Обработка достижений…',
      bulkWorkerResettingAchievements: 'Сброс достижений…',
      bulkWorkerPausedBetweenGames: 'Пауза между играми',
      bulkWorkerFinishingCurrentGame: 'Завершает текущую игру перед паузой…',
      bulkWorkerStoppingAfterCurrentGame: 'Остановится после текущей игры…',
      bulkWorkerResuming: 'Продолжение очереди…',
      bulkWorkerCompleted: 'Очередь завершена',
      bulkWorkerStopped: 'Очередь остановлена',
      bulkWorkerPaused: 'Очередь приостановлена',
      bulkWorkerResumedAfterRestart: 'Восстановлено после перезапуска; ожидает продолжения',
      bulkWorkerPersistenceFailed: 'Не удалось сохранить очередь на диск; обработка приостановлена',
      bulkResultDone: 'Успешно',
      bulkResultSkipped: 'Пропущено',
      bulkResultError: 'Ошибка',
      bulkResultStatsUnavailable: 'Статистика недоступна',
      bulkResultSaveFailed: 'Не удалось сохранить',
      bulkReportEmpty: 'Проблемных игр нет.',
      bulkNoGames: 'Выберите игры для массовой обработки.',
      bulkActiveConflict: 'Сначала остановите активную обработку и вернитесь в главное меню.',
      bulkConfirmRequired: 'Подтвердите предупреждение перед запуском массовой обработки.',
      btnSync: 'Синхронизировать',
      kpiTotalGames: 'Игр в библиотеке',
      kpiInstalled: 'Установлено',
      kpiInstalledGames: 'Установлено игр',
      kpiOwned: 'Подтверждено Steam',
      kpiClient: 'Статус Steam',
      steamOffline: 'Не запущен',
      steamOnline: 'В сети',
      steamSearching: 'Поиск…',
      searchLibPh: 'Поиск по названию или AppID (Ctrl+F)...',
      filterAll: 'Все',
      libFavorites: 'Избранное',
      libSort: 'Сортировка библиотеки',
      libSortInstalled: 'Сначала установленные',
      libSortName: 'По названию',
      libSortRecent: 'По последнему запуску',
      libPosters: 'Постеры',
      libTiles: 'Плитки',
      libList: 'Список',
      libSize: 'Размер',
      libSizeSmall: 'Мелкие карточки',
      libSizeMedium: 'Средние карточки',
      libSizeLarge: 'Крупные карточки',
      libSelect: 'Выбрать игры',
      libExitSelection: 'Выйти из выбора',
      libSelectAllOwned: 'Выбрать все доступные игры',
      libSelectGame: 'Выбрать для массовой обработки',
      libCount: 'Игр: {total} · Установлено: {installed}',
      libPages: 'Страницы библиотеки',
      libPrevious: 'Назад',
      libNext: 'Далее',
      libPageCount: '{from}–{to} из {total}',
      libGameMenu: 'Действия · {name}',
      libOpenAchievements: 'Открыть достижения',
      libAddFavorite: 'Добавить в избранное',
      libRemoveFavorite: 'Убрать из избранного',
      libFavoriteLogin: 'Войдите в Steam, чтобы сохранять избранное.',
      libStorageError: 'Не удалось сохранить настройки библиотеки.',
      libPlaytimeUnknown: 'Время игры неизвестно',
      libFavoritesEmpty: 'Добавьте игры в избранное через меню «⋯» на карточке.',
      filterInstalled: 'Установлены',
      sortDefault: 'Сначала установленные',
      sortName: 'По названию (А–Я)',
      sortAppId: 'По AppID',
      sortLastPlayed: 'По последнему запуску',
      sortPlaytime: 'По времени игры',
      btnShowMore: 'Показать ещё',
      libEmptyTitle: 'Игры не найдены',
      libEmptyDesc: 'Нажмите «Синхронизировать», чтобы просканировать Steam, или введите запрос в поиск.',
      achPickTitle: 'Игра не выбрана',
      achPickDesc: 'Откройте нужную игру из библиотеки — для неё откроется окно достижений.',
      btnToLibrary: 'К библиотеке',
      btnBackLib: 'К библиотеке',
      btnCloseGame: 'Завершить процесс',
      statTotal: 'всего',
      statUnlocked: 'открыто',
      statLocked: 'закрыто',
      statHidden: 'скрытых',
      schemaWarnTitle: 'Схема достижений пока не загружена',
      schemaWarnDesc: 'SMH запрашивает схему у Steam. Запускать игру вручную не требуется.',
      searchAchPh: 'Поиск достижений (Ctrl+F)...',
      achFilterLocked: 'Закрытые',
      achFilterUnlocked: 'Открытые',
      achFilterHidden: 'Скрытые',
      btnSelLocked: 'Выбрать закрытые',
      btnUnselAll: 'Снять выбор',
      btnLockSelected: 'Закрыть выбранные',
      btnSortRarity: 'По редкости',
      btnSortSchema: 'По базе',
      btnSaveJson: 'Сохранить JSON',
      btnLoadJson: 'Загрузить JSON',
      btnResetAll: 'Полный сброс',
      thAchievement: 'Достижение',
      thDelay: 'Пауза (мм:сс)',
      thExact: 'Время открытия',
      thOrder: 'Порядок',
      thStatus: 'Статус',
      achEmptyTitle: 'Ничего не найдено',
      achEmptyDesc: 'Измените фильтр или поисковый запрос.',
      lblPresets: 'ПРЕСЕТЫ:',
      presetAll: 'Всё сразу',
      presetStory: 'Сюжет (25–55м)',
      presetSide: 'Побочки (8–20м)',
      presetFast: 'Быстро (4–7с)',
      btnApply: 'Применить',
      btnRunSched: 'Запустить планировщик',
      btnStopSched: 'Остановить',
      schedulerGuideTitle: 'Как запланировать достижения',
      schedulerStep1Title: '1. Выберите достижения',
      schedulerStep1Body: 'Поставьте галочки у закрытых достижений, которые нужно открыть.',
      schedulerStep2Title: '2. Задайте время',
      schedulerStep2Body: 'Для каждого достижения укажите паузу или время на часах. Пресеты применяются к выбранным строкам.',
      schedulerStep3Title: '3. Запустите очередь',
      schedulerStep3Body: 'Нажмите кнопку запуска и оставьте это окно открытым до завершения очереди.',
      schedulerDelayHelp: 'Пауза после предыдущего достижения. Формат мм:сс или чч:мм:сс.',
      schedulerExactHelp: 'Локальное время на компьютере, формат чч:мм. Если оно уже прошло, запуск будет завтра.',
      schedulerDelayPlaceholder: 'мм:сс',
      schedulerExactPlaceholder: 'чч:мм',
      schedulerCustomPlaceholder: 'мм:сс',
      schedulerCustomTitle: 'Задержка: минуты:секунды или часы:минуты:секунды',
      schedulerApplySelected: 'Применить к выбранным',
      chainBadge: 'Цепочка',
      gameInstalled: 'Установлена',
      gameOwned: 'Доступна аккаунту',
      gameNoAccess: 'Нет действующего права доступа',
      gameAccountChanged: 'Аккаунт изменился. Откройте игру заново из текущей библиотеки.',
      gameNoAchievements: 'У этой игры нет достижений.',
      gameCached: 'Кэш',
      hiddenBadge: 'Скрытое',
      hiddenAchievement: 'Скрытое достижение',
      hiddenAchievementTitle: 'Скрытое достижение (спойлер)',
      spoilerShow: 'Показать',
      spoilerHide: 'Скрыть',
      spoilerHelp: 'Нажмите «Показать», чтобы раскрыть описание и иконку',
      queueImmediately: 'В очереди • Сразу',
      noGameSelected: 'Сначала откройте игру',
      deleteTitle: 'Удалить',
      loadTitle: 'Загрузить',
      minuteShort: 'мин',
      taskCount: 'задач',
      gameHours: 'ч',
      statusRunning: 'ВЫПОЛНЯЕТСЯ',
      confirmLockTitle: 'Выборочное закрытие',
      confirmLockBody: 'Закрыть обратно выбранные достижения ({count} шт.)?',
      confirmResetTitle: 'Полный сброс прогресса',
      confirmResetBody: 'Сбросить достижения? План восстановления содержит только ID открытых достижений. Исходные даты не восстанавливаются.',
      selectUnlockedWarning: 'Отметьте открытые достижения.',
      chainGuideTitle: 'Как работает цепочка игр',
      chainStep1: 'Сохраните план JSON на странице достижений нужной игры.',
      chainStep2: 'Добавьте один или несколько JSON-планов в очередь и расставьте их по порядку.',
      chainStep3: 'Нажмите «Запустить цепочку». Игры и планы выполняются по очереди.',
      chainTitle: 'Цепочки планов',
      chainSubtitle: 'Последовательное выполнение JSON-расписаний для разных игр',
      btnAddJson: '+ Добавить JSON',
      btnClear: 'Очистить',
      btnStartChain: 'Запустить цепочку',
      btnStopChain: 'Остановить цепочку',
      chainRunningText: 'Выполнение цепочки...',
      schedulerNamePh: 'Название расписания',
      schedulerSaveTemplate: 'Сохранить шаблон',
      schedulerSearchPh: 'Поиск по названию или AppID',
      quickSchedule: 'Быстрое расписание',
      quickScheduleHelp: 'Добавляет выбранные достижения этой игры в очередь. После добавления запустите цепочку выше.',
      schedulerGameLabel: 'Игра',
      schedulerDelayLabel: 'Запуск через',
      schedulerAddTask: 'Добавить в расписание',
      schedulerQueueTitle: 'Очередь выполнения',
      schedulerSavedTitle: 'Сохранённые расписания',
      schedulerHistoryTitle: 'История',
      schedulerNext: 'Следующая задача',
      schedulerRemaining: 'Осталось',
      schedulerPause: 'Пауза',
      schedulerResume: 'Продолжить',
      schedulerSkip: 'Пропустить',
      schedulerRetry: 'Повторить ошибку',
      emptySchedules: 'Нет сохранённых расписаний',
      emptyHistory: 'История выполнения пуста',
      chainEmptyTitle: 'Список цепочки пуст',
      chainEmptyDesc: 'Сохраните JSON-планы в играх и добавьте их сюда — программа выполнит их по очереди.',
      btnPickJson: '+ Выбрать JSON-планы',
      setTitle: 'Настройки и оформление',
      setSubtitle: 'Сохраняются для всех окон и применяются сразу',
      btnResetDefaults: 'Сбросить стиль',
      setThemeTitle: 'Цветовая тема',
      themeMidnight: 'Тёмно-синий',
      themeSlate: 'Графитовый',
      themeAmoled: 'Чёрный',
      themeSteam: 'Классика Valve',
      themePurple: 'Индиго',
      themeWarm: 'Тёплый',
      setLangBehaviorTitle: 'Язык и поведение',
      setLangLabel: 'Язык интерфейса',
      setSpoilersTitle: 'Скрывать спойлеры по умолчанию',
      setSpoilersDesc: 'Скрывает названия и описания секретных достижений',
      faqTitle: 'Справка и горячие клавиши',
      faqSubtitle: 'Простые ответы о том, как всё устроено',
      btnOpenBackups: 'Открыть папку бэкапов',
      faqQ1: 'Почему при нажатии на игру открывается отдельное окно?',
      faqA1: 'Steam привязывает одно подключение к конкретной игре (AppID). Отдельное окно не даёт играм мешать друг другу и позволяет открыть сразу несколько игр.',
      faqQ2: 'Как открыть или закрыть достижения по расписанию?',
      faqA2: 'Отметьте достижения, задайте для них паузу или время на часах, затем запустите очередь. Пресеты применяются к выбранным достижениям. Оставьте окно открытым до завершения.',
      faqQ3: 'Как работают «Цепочки планов»?',
      faqA3: 'Сначала сохраните JSON-планы в нужных играх, затем добавьте их в раздел «Цепочки планов». Программа выполнит их один за другим в заданном порядке.',
      faqQ4: 'Пишет «Файл схемы не найден» — что делать?',
      faqA4: 'SMH запрашивает схему достижений у клиента Steam. Устанавливать или запускать игру вручную не требуется.',
      faqQ5: 'Есть ли страховка перед полным сбросом?',
      faqA5: 'Перед сбросом автоматически создаётся JSON-бэкап в папке бэкапов. Массовая обработка пишет этапы, результаты и ошибки в файл bulk_processing.log в папке данных SMH.',
      hkTitle: 'Горячие клавиши',
      hkSearch: 'Поиск по играм или достижениям',
      hkEsc: 'Закрыть окно подтверждения',
      hkEnter: 'Применить свой таймер',
      hkDevTools: 'Открыть DevTools WebView2',
      aboutVer: 'Версия',
      aboutRender: 'Рендер',
      aboutDir: 'Данные',
      modalTitle: 'Подтверждение',
      modalCancel: 'Отмена',
      modalOk: 'Подтвердить'
    },
    english: {
      brandSub: 'STEAM MANAGER',
      navWorkspace: 'SECTIONS',
      navLibrary: 'Library',
      navAchievements: 'Achievements',
      navChains: 'Plan Chains',
      navGameTime: 'Playtime',
      gameTimeDevTitle: 'In development',
      gameTimeTitle: 'Playtime', gameTimeWaitingSteam: 'Checking Steam…',
      gameTimeSingleLimit: 'One active game', gameTimeActive: 'Active session',
      gameTimeAdd: 'Add games', gameTimeStopAll: 'Stop all', gameTimeSessions: 'Game sessions',
      steamRecoveryStop: 'End detected SMH sessions',
      gameTimeTray: 'Minimize to tray', gameTimeQueuedCount: 'Queued', gameTimeGroupTime: 'Group time', gameTimeSumTime: 'Total across games',
      gameTimeSortOrder: 'Launch order', gameTimeSortRemaining: 'By time remaining', gameTimeSortElapsed: 'By session duration',
      gameTimeStopSelected: 'Stop selected', gameTimeChangeGoal: 'Change goal', gameTimeExtend: 'Add time', gameTimeApply: 'Apply',
      gameTimeEstimatedRemaining: 'Estimated time remaining', gameTimeNoMatches: 'No matching sessions',
      gameTimePresetLoad: 'Load set', gameTimePresetDelete: 'Delete set', gameTimePresetSave: 'Save set',
      gameTimePresetName: 'Set name', gameTimeNoPreset: 'Saved sets', gameTimeRetry: 'Start again',
      gameTimeRetryErrors: 'Retry failed games', gameTimeShort12Hours: '12h', gameTimeShort24Hours: '24h',
      gameTimeActiveCount: 'Active games', gameTimeOverallElapsed: 'Overall session time', gameTimeCompletedCount: 'Completed this run',
      gameTimeAddTitle: 'Add games', gameTimeSortName: 'By name', gameTimeSortPlaytime: 'By playtime',
      gameTimeSelected: 'Selected:', gameTimeCommonSettings: 'Selected game settings', gameTimeCommonHint: 'Shared for this launch',
      gameTimeByTime: 'By time', gameTimeUntilGoal: 'Until goal', gameTimeStartSelected: 'Start selected',
      gameTimeStopping: 'Stopping…', gameTimeStarting: 'Starting…', gameTimeRunning: 'Active', gameTimeAlreadyActive: 'Already active',
      gameTimeIndividual: 'Per game', gameTimeUseCommon: 'Use shared settings', gameTimePerGame: 'This game', gameTimeTargetMode: 'Steam goal',
      gameTimeShort1Hour: '1h', gameTimeShort3Hours: '3h', gameTimeShort8Hours: '8h',
      gameTimeNew: 'New session', gameTimeChoose: 'Choose a game from your library',
      gameTimeSearch: 'Search by name or AppID', gameTimeNoGames: 'No eligible library games.',
      gameTimePickerHint: 'Showing the first 100 games. Search to find the rest.',
      gameTimeDuration: 'Session duration', gameTime1Hour: '1 hour', gameTime3Hours: '3 hours',
      gameTime8Hours: '8 hours', gameTimeCustom: 'Custom', gameTimeUnlimited: 'Unlimited',
      gameTimeCustomMinutes: 'Minutes', gameTimeTarget: 'Target total Steam playtime (optional)',
      gameTimeTargetPlaceholder: 'For example, 100 hours',
      gameTimeTargetNote: 'The target uses the latest confirmed Steam playtime. Steam updates can be delayed.',
      gameTimeStart: 'Start session', gameTimeStop: 'Stop session',
      gameTimeEmpty: 'No active sessions. Choose a game to begin.',
      gameTimeSteamTotal: 'Confirmed Steam playtime', gameTimeSteamUnavailable: 'Confirmed playtime unavailable',
      gameTimeSessionElapsed: 'Local session time', gameTimeRemaining: 'Time to auto stop',
      gameTimeSessionUnlimited: 'Unlimited', gameTimeSteamLag: 'Latest Steam data; updates can be delayed.',
      gameTimeCached: 'SMH library cache',
      gameTimeSteamOffline: 'Steam is disconnected. Start the client and sign in.',
      gameTimeSteamOnline: 'Steam connected', gameTimeNoPlaytime: 'Steam playtime has not been loaded',
      gameTimeBusy: 'Starting session…', gameTimeSelectFirst: 'Choose a game from the list.',
      navSettings: 'Settings',
      navFaq: 'Help',
      libTitle: 'Game Library',
      libSubtitle: 'Pick a game — it opens in its own achievements window',
      bulkTitle: 'Bulk processing',
      bulkSelectGame: 'Select',
      bulkSelectionCount: 'Selected games: {count}',
      bulkSelectAll: 'Select all',
      bulkClearSelection: 'Clear selection',
      bulkWarning: 'Bulk operations run sequentially. Each recovery plan contains unlocked IDs without original dates.',
      bulkUnlock: 'Unlock all locked achievements',
      bulkReset: 'Reset achievements for selected games',
      bulkProgressTitle: 'Bulk processing progress',
      bulkSucceeded: 'succeeded',
      bulkSkipped: 'skipped',
      bulkErrors: 'errors',
      bulkStatsUnavailable: 'stats unavailable',
      bulkSaveFailed: 'save failed',
      bulkRemaining: 'remaining',
      bulkPause: 'Pause',
      bulkResume: 'Resume',
      bulkStop: 'Stop queue',
      bulkSaveReport: 'Save JSON report',
      bulkAck: 'I have read the warning and understand the possible consequences.',
      bulkDisclaimer: 'Some games may have their own protection systems, server checks, and developer rules. Third-party achievement statistics services may also restrict leaderboard participation.\n\nUse this feature with care. SMH cannot guarantee that Valve or game developers will not impose sanctions.',
      bulkNotificationTip: 'Recommendation: turn off Steam achievement notifications before bulk processing.',
      bulkNotificationHowTo: 'How to do this',
      asfTitle: 'Card Farming',
      farmSettings: 'ASF settings',
      farmClose: 'Close',
      farmDiagnostics: 'ASF diagnostics',
      farmOpenDiagnostics: 'Open diagnostics',
      farmStart: 'Start farming',
      farmCancel: 'Cancel',
      farmRetry: 'Retry',
      farmSetup: 'Set up bot',
      farmSignIn: 'Confirm sign-in',
      farmSteamOffline: 'Steam disconnected',
      farmAsfOff: 'ASF is off',
      farmAsfStarting: 'Starting ASF…',
      farmAsfReady: 'ASF is ready',
      farmAsfChecking: 'Checking ASF status…',
      farmAsfError: 'ASF could not complete the action. Close other SMH processes and try again.',
      farmAsfUnavailable: 'Cannot reach ASF',
      farmSteamRequired: 'Open Steam and sign in',
      farmSavingRequired: 'Save your ASF settings',
      farmSetupRequired: 'ASF bot setup required',
      farmAuthRequired: 'ASF connected · confirm Steam sign-in',
      farmSigningIn: 'ASF is connecting to Steam…',
      farmWorking: 'Running command…',
      farmConfirmSwitch: 'Confirm the switch',
      farmHoursShort: '{0} h',
      farmEstimateShort: '~{0} min',
      farmEstimateHours: '~{0} h {1} min',
      farmCardsLeft: 'Cards remaining',
      farmElapsed: 'Farming time',
      farmSinceObserved: 'Since detected in SMH',
      farmActiveGames: 'Games in progress',
      farmEstimate: 'Estimated time left',
      farmEstimateHint: 'ASF estimate',
      farmQueue: 'Game queue',
      farmAll: 'All',
      farmInProgress: 'In progress',
      farmWaiting: 'Waiting',
      farmUnavailable: 'Queue data is unavailable. Check the bot’s Steam connection.',
      farmNoGames: 'No games in this category.',
      farmConnected: 'Steam connected',
      farmActive: 'Farming',
      farmPaused: 'Paused',
      farmCardsCount: 'Cards remaining: {0}',
      farmGamesCount: 'Games: {0}',
      farmPlaytime: 'Steam playtime: {0} h',
      asfIntro: 'Set up ASF once, then start it and manage the bot here.',
      asfStepConnect: 'Connection', asfStepConnectHelp: 'Technical settings are filled in automatically. Enter the bot name and save.',
      asfTechnical: 'Additional ASF settings', asfFarmTitle: 'Choose a mode',
      asfFarmHelp: 'Only one task runs at a time. SMH will finish the current operation before switching.',
      asfGuideTitle: 'First run: quick guide',
      asfGuideStep1: 'ASF is shipped with SMH. Check the ArchiSteamFarm.exe path and IPC address, then enable and save ASF IPC.',
      asfGuideStep2: 'Enter a bot name, save the settings, check the connection, then create the bot below.',
      asfGuideStep3: 'Enter the login and password for the Steam account shown in SMH. ASF encrypts the password; SMH does not save it.',
      asfGuideStep4: 'Confirm the account and creation. ASF restarts, loads the configuration, and starts logging in.',
      asfGuideStep5: 'If Steam Guard or 2FA is requested, submit the one-time code below. Then manage farming here.',
      asfGuideNote: 'Steam Guard may be required on the bot’s first login; follow ASF’s own prompts.',
      asfOpenGenerator: 'Open the official ASF config generator',
      asfCreateTitle: 'Create a bot in SMH',
      asfBotSetup: 'Bot and Steam sign-in',
      asfCreateHelp: 'Enter credentials for the Steam account shown above. ASF will encrypt the password; SMH will not save it.',
      asfSteamLogin: 'Steam login', asfSteamPassword: 'Steam password',
      asfSameAccount: 'I confirm these credentials belong to the Steam account shown above.',
      asfCreateButton: 'Create and connect bot',
      asfRestartNote: 'ASF will restart to load the new configuration; its other bots will temporarily disconnect too.',
      asfCodeType: 'Code type', asfSteamGuard: 'Steam Guard', asfTwoFactor: 'Mobile 2FA code',
      asfCode: 'Verification code', asfSubmitCode: 'Send code to ASF',
      asfCreateConfirm: 'Save the new bot configuration with autostart disabled?',
      asfEditCredentials: 'Edit Steam sign-in details',
      asfUpdateConfirm: 'Update the Steam login and password for the bound bot?',
      asfUpdateButton: 'Save sign-in details',
      sidebarResize: 'Resize sidebar', schedulerResize: 'Resize scheduler panel',
      navAsf: 'Card farming', asfAccountHeading: 'Account', asfFarmHeading: 'Farming', asfHelpLink: 'Card farming · ASF IPC',
      asfSwitch: 'Switch', asfConfirmStopProcess: 'Stop the ASF process started by SMH? Its bots will stop.',
      asfConfirmBotAction: 'Run the command “{action}” for account {account}?',
      refreshGameStatsConfirm: 'Fetch live achievements? If ASF integration is enabled, SMH may stop the bound bot.',
      asfSwitchToFarm: 'SMH is using a Steam game session. Starting card farming will end that session. Continue?',
      asfCloseGameWindows: 'SMH is using a Steam game session. To start farming, SMH will close the achievement windows that Steam tracks as running games. Other windows will stay open. Continue?',
      asfAccountLabel: 'Steam account', asfExecutableLabel: 'ASF executable',
      asfExecutablePlaceholder: 'Path to ArchiSteamFarm.exe', asfBrowse: 'Browse',
      asfAddressLabel: 'IPC address', asfPasswordLabel: 'IPC password',
      asfPasswordPlaceholder: 'Leave blank to keep the saved password', asfBotLabel: 'ASF bot name',
      asfEnabledLabel: 'Use ASF IPC', asfLeaveRunningLabel: 'Keep ASF running after SMH closes',
      asfSave: 'Save', asfCheck: 'Check connection',
      asfProcessHelp: '“Start ASF” launches the separate ASF process. The “Start” button below connects the Steam bot. ASF’s console is hidden when launched by SMH.',
      asfStartProcess: 'Start ASF', asfStopProcess: 'Stop ASF',
      asfStageProcess: 'Starting ASF process', asfStageCore: 'Initializing ASF process',
      asfStageGlobalDatabaseAndServices: 'Initializing database and services',
      asfStagePlugins: 'Loading ASF plugins', asfStageWaitingForIpc: 'Waiting for IPC to become ready',
      asfInitialSetupHelp: 'ASF first-time setup may take several minutes. SMH will continue automatically when initialization finishes.',
      asfQueuedCreate: 'Bot creation is held in memory and will be sent once when IPC is ready. You do not need to click again.',
      asfStoppedBeforeIpc: 'ASF stopped before IPC became ready. The form entries remain on screen.',
      asfConfirmStopDuringInit: 'IPC is not ready yet. SMH will try a graceful ASF shutdown first and, if unavailable, stop only its own process. A forced stop may interrupt a database write. Continue?',
      asfBotStart: 'Start bot', asfBotResume: 'Resume farming', asfBotPause: 'Pause',
      asfBotStop: 'Stop bot', asfAdvanced: 'Bindings and recovery',
      bulkNotificationStep1: 'In Steam, open Settings → Notifications.',
      bulkNotificationStep2: 'Turn off the achievement popup and sound.',
      bulkNotificationNote: 'Option names and locations can vary between client versions.',
      bulkConfirmCount: 'Selected games to process: {count}.',
      bulkConfirmUnlockTitle: 'Confirm bulk unlock',
      bulkConfirmResetTitle: 'Confirm bulk reset',
      bulkOperationUnlock: 'Bulk unlock',
      bulkOperationReset: 'Bulk reset',
      bulkStatusIdle: 'Not started',
      bulkStatusRunning: 'Running',
      bulkStatusPausing: 'Finishing current game',
      bulkStatusPaused: 'Paused',
      bulkStatusStopped: 'Stopped',
      bulkStatusCompleted: 'Completed',
      bulkWorkerStarting: 'Starting queue…',
      bulkWorkerConnecting: 'Connecting to Steamworks…',
      bulkWorkerStartingWorker: 'Launching the SMH window for this game…',
      bulkWorkerWorkerRunning: 'The SMH window is processing this game…',
      bulkWorkerRequestingStats: 'Waiting for Steam stats…',
      bulkWorkerCreatingBackup: 'Creating backup…',
      bulkWorkerUnlockingAchievements: 'Processing achievements…',
      bulkWorkerResettingAchievements: 'Resetting achievements…',
      bulkWorkerPausedBetweenGames: 'Paused between games',
      bulkWorkerFinishingCurrentGame: 'Finishing current game before pausing…',
      bulkWorkerStoppingAfterCurrentGame: 'Will stop after the current game…',
      bulkWorkerResuming: 'Resuming queue…',
      bulkWorkerCompleted: 'Queue completed',
      bulkWorkerStopped: 'Queue stopped',
      bulkWorkerPaused: 'Queue paused',
      bulkWorkerResumedAfterRestart: 'Restored after restart; waiting to resume',
      bulkWorkerPersistenceFailed: 'Could not save the queue; processing paused',
      bulkResultDone: 'Succeeded',
      bulkResultSkipped: 'Skipped',
      bulkResultError: 'Error',
      bulkResultStatsUnavailable: 'Stats unavailable',
      bulkResultSaveFailed: 'Save failed',
      bulkReportEmpty: 'No problem games.',
      bulkNoGames: 'Select games for bulk processing.',
      bulkActiveConflict: 'Stop active processing and return to the main menu first.',
      bulkConfirmRequired: 'Acknowledge the warning before starting bulk processing.',
      btnSync: 'Sync Library',
      kpiTotalGames: 'Games in Library',
      kpiInstalled: 'Installed',
      kpiInstalledGames: 'Installed games',
      kpiOwned: 'Verified by Steam',
      kpiClient: 'Steam Status',
      steamOffline: 'Not running',
      steamOnline: 'Online',
      steamSearching: 'Searching…',
      searchLibPh: 'Search by name or AppID (Ctrl+F)...',
      filterAll: 'All',
      libFavorites: 'Favorites',
      libSort: 'Sort library',
      libSortInstalled: 'Installed first',
      libSortName: 'By name',
      libSortRecent: 'By last played',
      libPosters: 'Posters',
      libTiles: 'Tiles',
      libList: 'List',
      libSize: 'Size',
      libSizeSmall: 'Small cards',
      libSizeMedium: 'Medium cards',
      libSizeLarge: 'Large cards',
      libSelect: 'Select games',
      libExitSelection: 'End selection',
      libSelectAllOwned: 'Select all available games',
      libSelectGame: 'Select for bulk actions',
      libCount: 'Games: {total} · Installed: {installed}',
      libPages: 'Library pages',
      libPrevious: 'Previous',
      libNext: 'Next',
      libPageCount: '{from}–{to} of {total}',
      libGameMenu: 'Actions · {name}',
      libOpenAchievements: 'Open achievements',
      libAddFavorite: 'Add to favorites',
      libRemoveFavorite: 'Remove from favorites',
      libFavoriteLogin: 'Sign in to Steam to save favorites.',
      libStorageError: 'Could not save your library preferences.',
      libPlaytimeUnknown: 'Playtime unavailable',
      libFavoritesEmpty: 'Add games from the card’s ⋯ menu.',
      filterInstalled: 'Installed',
      sortDefault: 'Installed first',
      sortName: 'By name (A–Z)',
      sortAppId: 'By AppID',
      sortLastPlayed: 'By last played',
      sortPlaytime: 'By playtime',
      btnShowMore: 'Show more',
      libEmptyTitle: 'No games found',
      libEmptyDesc: 'Click Sync Library to scan Steam or type a search query.',
      achPickTitle: 'No game selected',
      achPickDesc: 'Open a game from the Library to launch its achievements window.',
      btnToLibrary: 'To Library',
      btnBackLib: 'Back to Library',
      btnCloseGame: 'End process',
      statTotal: 'total',
      statUnlocked: 'unlocked',
      statLocked: 'locked',
      statHidden: 'hidden',
      schemaWarnTitle: 'Achievement schema is not loaded yet',
      schemaWarnDesc: 'SMH is requesting the schema from Steam. You do not need to launch the game manually.',
      searchAchPh: 'Search achievements (Ctrl+F)...',
      achFilterLocked: 'Locked',
      achFilterUnlocked: 'Unlocked',
      achFilterHidden: 'Hidden',
      btnSelLocked: 'Select locked',
      btnUnselAll: 'Clear selection',
      btnLockSelected: 'Lock selected',
      btnSortRarity: 'By rarity',
      btnSortSchema: 'By schema',
      btnSaveJson: 'Save JSON',
      btnLoadJson: 'Load JSON',
      btnResetAll: 'Full reset',
      thAchievement: 'Achievement',
      thDelay: 'Wait (mm:ss)',
      thExact: 'Unlock at',
      thOrder: 'Order',
      thStatus: 'Status',
      achEmptyTitle: 'Nothing found',
      achEmptyDesc: 'Try another filter or search query.',
      lblPresets: 'PRESETS:',
      presetAll: 'All at once',
      presetStory: 'Story (25–55m)',
      presetSide: 'Side (8–20m)',
      presetFast: 'Fast (4–7s)',
      btnApply: 'Apply',
      btnRunSched: 'Start scheduler',
      btnStopSched: 'Stop',
      schedulerGuideTitle: 'Schedule achievements in three steps',
      schedulerStep1Title: '1. Select achievements',
      schedulerStep1Body: 'Check the locked achievements you want to unlock.',
      schedulerStep2Title: '2. Set the timing',
      schedulerStep2Body: 'Set a delay or a clock time for each achievement. Presets apply to the selected rows.',
      schedulerStep3Title: '3. Start the queue',
      schedulerStep3Body: 'Start the scheduler and keep this window open until the queue finishes.',
      schedulerDelayHelp: 'Wait after the previous achievement. Use mm:ss or hh:mm:ss.',
      schedulerExactHelp: 'Your computer’s local time, in HH:mm format. If the time has passed, it runs tomorrow.',
      schedulerDelayPlaceholder: 'mm:ss',
      schedulerExactPlaceholder: 'HH:mm',
      schedulerCustomPlaceholder: 'mm:ss',
      schedulerCustomTitle: 'Delay: minutes:seconds or hours:minutes:seconds',
      schedulerApplySelected: 'Apply to selected',
      chainBadge: 'Chain',
      gameInstalled: 'Installed',
      gameOwned: 'Available to this account',
      gameNoAccess: 'No valid access to this game',
      gameAccountChanged: 'The account changed. Reopen this game from the current library.',
      gameNoAchievements: 'This game has no achievements.',
      gameCached: 'Cached',
      hiddenBadge: 'Hidden',
      hiddenAchievement: 'Hidden achievement',
      hiddenAchievementTitle: 'Hidden achievement (spoiler)',
      spoilerShow: 'Show',
      spoilerHide: 'Hide',
      spoilerHelp: 'Click “Show” to reveal the description and icon',
      queueImmediately: 'Queued • Immediately',
      noGameSelected: 'Open a game first',
      deleteTitle: 'Delete',
      loadTitle: 'Load',
      minuteShort: 'min',
      taskCount: 'tasks',
      gameHours: 'h',
      statusRunning: 'RUNNING',
      confirmLockTitle: 'Lock selected achievements',
      confirmLockBody: 'Lock the selected achievements again ({count})?',
      confirmResetTitle: 'Reset achievement progress',
      confirmResetBody: 'Clear achievements? The recovery plan saves unlocked IDs only. Original unlock dates cannot be restored.',
      selectUnlockedWarning: 'Select unlocked achievements first.',
      chainGuideTitle: 'How a multi-game chain works',
      chainStep1: 'Save a JSON plan from the achievements page for each game.',
      chainStep2: 'Add the JSON plans here and arrange them in the order you want.',
      chainStep3: 'Click “Start chain”. Each game plan runs one after another.',
      chainTitle: 'Plan Chains',
      chainSubtitle: 'Run JSON schedules sequentially across games',
      btnAddJson: '+ Add JSON',
      btnClear: 'Clear',
      btnStartChain: 'Start chain',
      btnStopChain: 'Stop chain',
      chainRunningText: 'Running chain...',
      schedulerNamePh: 'Schedule name',
      schedulerSaveTemplate: 'Save template',
      schedulerSearchPh: 'Search by name or AppID',
      quickSchedule: 'Quick schedule',
      quickScheduleHelp: 'Adds the selected achievements from this game to the queue. Start the chain above when you are ready.',
      schedulerGameLabel: 'Game',
      schedulerDelayLabel: 'Start in',
      schedulerAddTask: 'Add to schedule',
      schedulerQueueTitle: 'Execution queue',
      schedulerSavedTitle: 'Saved schedules',
      schedulerHistoryTitle: 'History',
      schedulerNext: 'Next task',
      schedulerRemaining: 'Remaining',
      schedulerPause: 'Pause',
      schedulerResume: 'Resume',
      schedulerSkip: 'Skip',
      schedulerRetry: 'Retry failed task',
      emptySchedules: 'No saved schedules',
      emptyHistory: 'Execution history is empty',
      chainEmptyTitle: 'Chain list is empty',
      chainEmptyDesc: 'Save JSON plans inside games and add them here to run them one by one.',
      btnPickJson: '+ Pick JSON plans',
      setTitle: 'Settings & Theme',
      setSubtitle: 'Shared across windows and applied immediately',
      btnResetDefaults: 'Reset style',
      setThemeTitle: 'Color Theme',
      themeMidnight: 'Dark blue',
      themeSlate: 'Graphite',
      themeAmoled: 'Black',
      themeSteam: 'Classic Valve',
      themePurple: 'Indigo',
      themeWarm: 'Warm',
      setLangBehaviorTitle: 'Language & Behavior',
      setLangLabel: 'Interface language',
      setSpoilersTitle: 'Hide spoilers by default',
      setSpoilersDesc: 'Masks titles and descriptions of hidden achievements',
      faqTitle: 'Help & Hotkeys',
      faqSubtitle: 'Plain answers on how everything works',
      btnOpenBackups: 'Open backups folder',
      faqQ1: 'Why does clicking a game open a separate window?',
      faqA1: 'Steam binds a connection to a single AppID. Separate windows prevent conflicts and let you open multiple games at once.',
      faqQ2: 'How do I unlock or lock achievements on a schedule?',
      faqA2: 'Select achievements, set a delay or a clock time for each one, then start the queue. Presets apply to selected achievements. Keep the window open until the queue finishes.',
      faqQ3: 'How do Plan Chains work?',
      faqA3: 'Save JSON plans inside games first, then add them to Plan Chains. They will run sequentially in order.',
      faqQ4: 'It says "Achievement schema file not found" — what now?',
      faqA4: 'SMH requests the achievement schema from the Steam client. Installing or launching the game manually is not required.',
      faqQ5: 'Is there a backup before a full reset?',
      faqA5: 'A JSON backup is saved before reset. Bulk processing writes its stages, results, and errors to bulk_processing.log in the SMH data folder.',
      hkTitle: 'Hotkeys',
      hkSearch: 'Search games or achievements',
      hkEsc: 'Close confirmation dialog',
      hkEnter: 'Apply custom timer',
      hkDevTools: 'Open WebView2 DevTools',
      aboutVer: 'Version',
      aboutRender: 'Renderer',
      aboutDir: 'Data folder',
      modalTitle: 'Confirmation',
      modalCancel: 'Cancel',
      modalOk: 'Confirm'
    }
  };

  const state = {
    page: 'library',
    shell: {
      isGameMode: false,
      activeAppId: 0,
      steamConnected: false,
      steamScanning: false,
      totalGames: 0,
      installedGames: 0,
      ownedGames: 0,
      totalAch: 0,
      unlockedAch: 0,
      hiddenAch: 0,
      settings: {}
    },
    library: [],
    bulk: { status: 'idle', results: [] },
    libFilter: 'all',
    libSearch: '',
    libSort: 'installed',
    libView: 'tile',
    libSize: 3,
    libPage: 0,
    libSelecting: false,
    achievements: [],
    achFilter: 'all',
    achSearch: '',
    achAppId: 0,
    chain: { running: false, paused: false, activeIndex: -1, items: [], schedules: [], history: [] },
    schedulerSearch: '',
    timeInputDrafts: new Map(),
    timeInputCommitTimers: new Map(),
    autoSwitchedToGame: false
  };

  const $ = id => document.getElementById(id);
  const esc = s => String(s == null ? '' : s).replace(/[&<>"']/g, c => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  }[c]));
  const coverUrl = id => `https://cdn.cloudflare.steamstatic.com/steam/apps/${id}/header.jpg`;
  const achIconUrl = (appId, hash) => hash
    ? `https://steamcdn-a.akamaihd.net/steamcommunity/public/images/apps/${appId}/${hash}`
    : '';

  function currentDict() {
    const lang = (state.shell && state.shell.settings && state.shell.settings.language) || 'russian';
    return I18N[lang] || I18N.russian;
  }

  const EN_BACKEND_TEXT = {
    'Открыто': 'Unlocked',
    'Закрыто': 'Locked',
    'Состояние недоступно': 'State unavailable',
    'pending': 'Pending',
    'running': 'Running',
    'completed': 'Completed',
    'done': 'Done',
    'stopped': 'Stopped',
    'error': 'Error',
    'skipped': 'Skipped',
    'Ошибка Steam': 'Steam error',
    'Steam не запущен': 'Steam is not running',
    'Готово к работе': 'Ready',
    'Steam запущен, аккаунт не обнаружен': 'Steam is running, but no account was found',
    'Расписание удалено: ': 'Schedule deleted: ',
    'Расписание сохранено: ': 'Schedule saved: ',
    'Расписание загружено: ': 'Schedule loaded: ',
    'Не удалось загрузить планов: ': 'Could not load plans: ',
    'Очередь выполнена.': 'Queue completed.',
    'В очереди • Сразу': 'Queued · Immediately',
    'Остановлено пользователем.': 'Stopped by user.',
    'Планировщик остановлен.': 'Scheduler stopped.',
    'Расписание не найдено.': 'Schedule not found.',
    'Нет подключения к игре.': 'Not connected to the game.',
    'Steam отклонил сброс достижений.': 'Steam rejected the achievement reset.',
    'Бэкап сохранён, статистика сброшена.': 'Backup saved and stats reset.',
    'Добавьте задачи в список расписания.': 'Add tasks to the schedule first.',
    'Неудачных задач для повторения нет.': 'There are no failed tasks to retry.',
    'Файл задачи для повтора не найден.': 'The task file for retry was not found.',
    'Не удалось создать файл расписания.': 'Could not create the schedule file.',
    'Задача добавлена в расписание.': 'Task added to the schedule.',
    'Список цепочки пуст.': 'The chain is empty.',
    'Вся цепочка игр завершена.': 'The game chain is complete.',
    'Цепочка остановлена.': 'Chain stopped.',
    'Синхронизация библиотеки...': 'Syncing library...',
    'Библиотека игр': 'Game library',
    'Закрытие окна завершит процесс программы, игровую сессию и текущие задачи. Продолжить?': 'Closing this window ends the app process, game session, and current tasks. Continue?',
    'Нет выбранных достижений для сохранения.': 'Select achievements before saving a plan.',
    'В открытой игре отметьте галочками достижения.': 'Select achievements in the open game.',
    'Откройте игру, выберите её в быстром расписании и отметьте достижения.': 'Open a game, select it in Quick Schedule, and select achievements.',
    'Планировщик остановлен.': 'Scheduler stopped.',
    'Очередь остановлена пользователем.': 'Queue stopped by user.',
    'Закройте окно, чтобы вернуться в хаб.': 'Close the window to return to the hub.',
    'Сначала откройте игру.': 'Open a game first.',
    'Введите паузу в формате мм:сс или чч:мм:сс.': 'Enter a delay as mm:ss or hh:mm:ss.',
    'Введите точное время в формате чч:мм или чч:мм:сс.': 'Enter a clock time as HH:mm or HH:mm:ss.',
    'Отметьте закрытые достижения и убедитесь, что игра подключена.': 'Select locked achievements and make sure the game is connected.',
    'Отметьте открытые достижения.': 'Select unlocked achievements first.',
    'Библиотека недоступна в окне игры. Закройте окно, чтобы вернуться в хаб.': 'The library is unavailable in a game window. Close it to return to the hub.',
    'Сначала откройте игру.': 'Open a game first.',
    'Очередь остановлена пользователем.': 'Queue stopped by user.',
    'Отсортировано по проценту игроков Steam.': 'Sorted by Steam player unlock rate.',
    'Глобальная редкость недоступна — сортировка по типу.': 'Global rarity is unavailable; sorted by type.',
    'Возвращён порядок из базы схемы.': 'Restored the order from the achievement schema.',
    'Планировщик остановлен.': 'Scheduler stopped.',
    'Сначала отметьте галочками нужные закрытые достижения.': 'Select the locked achievements you want first.',
    'Отметьте закрытые достижения и убедитесь, что игра подключена.': 'Select locked achievements and make sure the game is connected.',
    'Отметьте открытые достижения.': 'Select unlocked achievements first.',
    'Введите паузу в формате мм:сс или чч:мм:сс.': 'Enter a delay as mm:ss or hh:mm:ss.',
    'Введите точное время в формате чч:мм или чч:мм:сс.': 'Enter a clock time as HH:mm or HH:mm:ss.',
    'Пресет применён': 'Preset applied',
    'Настройки сброшены по умолчанию.': 'Settings reset to defaults.',
    'План сохранён: ': 'Plan saved: ',
    'Не удалось прочитать файл плана: ': 'Could not read the plan file: ',
    'Не удалось прочитать файл плана.': 'Could not read the plan file.',
    'Загружено достижений: ': 'Achievements loaded: ',
    'Закрыто достижений: ': 'Achievements locked: ',
    'Задача добавлена в расписание.': 'Task added to the schedule.',
    'Открыто окно игры (AppID ': 'Opened game window (AppID ',
    'Ошибка подключения к AppID ': 'Could not connect to AppID ',
    'Ошибка выполнения: ': 'Execution error: ',
    'Ошибка цепочки: ': 'Chain error: ',
    'Ошибка команды: ': 'Command error: ',
    'Не удалось открыть папку бэкапов: ': 'Could not open the backups folder: ',
    'Не удалось открыть окно игры: ': 'Could not open the game window: ',
    'Не удалось определить путь к исполняемому файлу.': 'Could not locate the application executable.',
    'Библиотека недоступна в окне игры. Закройте окно, чтобы вернуться в хаб.': 'The library is unavailable in a game window. Close it to return to the hub.',
    'Закрытие этого окна остановит его задачи и завершит только текущую игровую сессию. Главное меню останется открытым. Продолжить?': 'Closing this window stops its tasks and ends only this game session. The main menu will stay open. Continue?',
    'Закрытие главного меню завершит все задачи и закроет открытые окна достижений. Продолжить?': 'Closing the main menu stops all tasks and closes every open achievements window. Continue?',
    'Подтвердите предупреждение перед запуском массовой обработки.': 'Acknowledge the warning before starting bulk processing.',
    'Выберите игры для массовой обработки.': 'Select games for bulk processing.',
    'Сначала остановите активную обработку и вернитесь в главное меню.': 'Stop active processing and return to the main menu first.',
    'Не удалось создать обязательную резервную копию. Сброс отменён.': 'Could not create the required backup. Reset was cancelled.',
    'Не удалось создать JSON-бэкап; изменения не выполнялись.': 'Could not create a JSON backup; no changes were made.',
    'Steam не подключил аккаунт или статистику игры.': 'Steam did not connect the account or game stats.',
    'Не удалось получить схему достижений для этой игры.': 'Could not load this game’s achievement schema.',
    'Steamworks отклонил запрос статистики.': 'Steamworks rejected the stats request.',
    'Steamworks отклонил сброс статистики.': 'Steamworks rejected the stats reset.',
    'Steamworks не принял сохранение изменений.': 'Steamworks did not accept the changes for saving.',
    'Steamworks не принял сброс достижений.': 'Steamworks rejected the achievement reset.',
    'Очередь остановлена после завершения текущей игры.': 'Queue stopped after the current game finished.',
    'Массовая обработка завершена. Итоговый отчёт готов.': 'Bulk processing completed. The final report is ready.',
    'Не удалось сохранить отчёт JSON.': 'Could not save the JSON report.',
    'Отчёт массовой обработки сохранён.': 'Bulk processing report saved.',
    'Не удалось сохранить очередь на диск. Обработка не запущена.': 'Could not save the queue to disk. Processing was not started.',
    'Не удалось сохранить состояние очереди. Она приостановлена.': 'Could not save the queue state. Processing has been paused.',
    'Не удалось определить путь к исполняемому файлу SAM.': 'Could not locate the SAM executable.',
    'Не удалось получить статистику Steam для этой игры.': 'Could not retrieve Steam stats for this game.',
    'Все достижения уже открыты; изменения не требовались.': 'All achievements were already unlocked; no changes were needed.',
    'Steamworks не принял сохранение изменений для части достижений.': 'Steamworks did not accept some achievement changes for saving.',
    'Окно SAM создало некорректный отчёт о работе.': 'The SAM window produced an invalid worker report.',
    'Не указан файл результата worker-процесса.': 'The worker result file was not specified.',
    'Некорректный путь отчёта worker-процесса.': 'The worker report path is invalid.',
    'Steam не прислал подтверждение получения статистики за отведённое время.': 'Steam did not confirm the stats request before the timeout.',
    'Steamworks принял сброс к сохранению.': 'Steamworks accepted the reset for saving.',
    'Остановлено пользователем до начала этой игры.': 'Stopped by the user before this game started.',
    'Дождитесь завершения массовой обработки перед синхронизацией библиотеки.': 'Wait for bulk processing to finish before syncing the library.',
    'Дождитесь завершения массовой обработки перед открытием игры.': 'Wait for bulk processing to finish before opening a game.',
    'Остановите массовую обработку перед запуском цепочки.': 'Stop bulk processing before starting a plan chain.',
    'Сначала продолжите или остановите сохранённую очередь.': 'Resume or stop the saved queue first.',
    'Ошибка массовой очереди: ': 'Bulk queue error: ',
    'Не удалось получить статистику Steamworks: ': 'Could not load Steamworks stats: ',
    'Не удалось запросить статистику Steamworks: ': 'Could not request Steamworks stats: ',
    'Не удалось запустить окно SAM для AppID ': 'Could not launch the SAM window for AppID ',
    'Окно SAM завершилось без итогового отчёта. Код процесса: ': 'The SAM window exited without a final report. Process code: ',
    'Не удалось обработать ': 'Could not process ',
    "Для открытия окна достижений запустите клиент Steam.": "Start the Steam client to open achievements.",
    "Для работы окон достижений запустите клиент Steam.": "Start the Steam client to use achievement windows.",
    "Для синхронизации библиотеки запустите клиент Steam.": "Start the Steam client before syncing the library.",
    "Откройте клиент Steam перед запуском окна достижений.": "Open the Steam client before opening achievements.",
    "Для массовой обработки необходимо запустить клиент Steam.": "Start the Steam client before bulk processing.",
    "Для запуска цепочки необходимо запустить клиент Steam.": "Start the Steam client before starting the chain.",
    "Цепочка завершена для переключения на фарм ASF.": "Chain ended to switch to ASF farming.",
    "Операция SAM завершена для переключения на ASF.": "SAM operation ended to switch to ASF.",
    "Не удалось освободить Steam после операции SAM.": "Steam could not be released after the SAM operation.",
    "Операция Steam прервана. Проверьте соединение и состояние ASF.": "Steam operation interrupted. Check the connection and ASF status.",
    "Не удалось прочитать настройки ASF.": "Could not read ASF settings.",
    "Проверка очереди фарма": "Checking the farming queue",
    "ASF запущен из SAM": "ASF started by SAM",
    "ASF уже запущен": "ASF is already running",
    "ASF не запущен": "ASF is not running",
    "Состояние процесса ASF неизвестно": "ASF process status is unknown",
    "Команда принята. Запускаем ASF.": "Command accepted. Starting ASF.",
    "ASF запущен. IPC доступен.": "ASF is running. IPC is available.",
    "ASF запущен. IPC доступен. Можно запускать бота.": "ASF is running. IPC is available. You can start the bot.",
    "Связь с IPC потеряна.": "IPC connection lost.",
    "ASF запускается: IPC открыл порт.": "ASF is starting: the IPC port is open.",
    "ASF запускается: загрузка плагинов.": "ASF is starting: loading plugins.",
    "ASF запускается: инициализация базы и сервисов.": "ASF is starting: initializing the database and services.",
    "ASF запускается: инициализация процесса.": "ASF is starting: initializing the process.",
    "ASF ещё инициализируется. Бот не создан; введённые данные формы остаются на экране. Дождитесь готовности IPC.": "ASF is still initializing. The bot was not created; the form entries remain on screen. Wait for IPC to become ready.",
    "ASF ещё выполняет инициализацию. Команда не отправлена; дождитесь готовности IPC.": "ASF is still initializing. The command was not sent; wait for IPC to become ready.",
    "IPC ASF недоступен. Команда не отправлена. Проверьте состояние процесса и локальные настройки IPC.": "ASF IPC is unavailable. The command was not sent. Check the process and local IPC settings.",
    "IPC ASF пока недоступен. Сначала запустите ASF и дождитесь IPC; введённые данные формы остаются на экране.": "ASF IPC is unavailable. Start ASF and wait for IPC; the form entries remain on screen.",
    "SAM не управляет запущенным процессом ASF; сторонний процесс не остановлен.": "SAM does not own this ASF process; the external process was not stopped.",
    "ASF уже завершил работу.": "ASF has already exited.",
    "Уже запущен ASF из другого каталога.": "ASF is already running from a different folder.",
    "Включите интеграцию ASF в настройках.": "Enable ASF integration in settings.",
    "Дождитесь готовности IPC и регистрации бота.": "Wait for IPC to become ready and the bot to be registered.",
    "ASF уже готовит фарм. Повторный запуск не требуется.": "ASF is already preparing to farm.",
    "Сначала передайте запрошенный ввод Steam Guard.": "Submit the requested Steam Guard input first.",
    "ASF ожидает ввод Steam Guard.": "ASF is waiting for Steam Guard input.",
    "Требуется код Steam Guard из письма.": "Enter the Steam Guard code from your email.",
    "Требуется мобильный код Steam Guard.": "Enter the mobile Steam Guard code.",
    "Требуется одобрить вход в приложении Steam.": "Approve the sign-in in the Steam app.",
    "Проверено: ": "Checked: ",
    "Команда подтверждена.": "Command confirmed.",
    "Команда не подтверждена: ": "Command unconfirmed: ",
    "Вход бота в Steam не подтверждён.": "The bot’s Steam sign-in is unconfirmed.",
    "Фарм карточек идёт.": "Card farming is active.",
    "Бот подключён. Steam ещё считает аккаунт занятым. ASF ждёт его освобождения.": "The bot is connected. ASF is waiting for Steam to release the account.",
    "Бот подключён. Фарм приостановлен.": "The bot is connected. Farming is paused.",
    "Бот подключён. ASF проверяет доступность фарма или ожидает карточки.": "The bot is connected. ASF is checking farming readiness or waiting for cards.",
    "Бот подключён. Состояние фарма пока неизвестно.": "The bot is connected. Farming status is unknown.",
    "ASF сообщил об ошибке входа: ": "ASF reported a sign-in error: ",
    "Бот уже подключается к Steam. Повторный запуск пропущен.": "The bot is already connecting to Steam.",
    "ASF не вернул актуальное состояние бота. Команда фарма не отправлена.": "ASF supplied no fresh bot status. The farming command was not sent.",
    "Steam ID подключённого бота не совпадает с привязкой SAM.": "The connected bot’s Steam ID differs from the saved SAM binding.",
    "Аккаунт занят другой операцией SAM или ASF. Обновите статус перед повтором.": "Another SAM or ASF operation is using this account. Refresh the status before trying again.",
    "Повторный запуск пропущен. Бот уже запущен или его остановка не подтверждена.": "Start skipped. The bot is already running or its stop is unconfirmed.",
    "SAM не подтвердил освобождение Steam. Команда фарма не отправлена.": "SAM could not confirm that Steam was released. The farming command was not sent.",
    "Нужно подтвердить закрытие окон с игровой сессией SAM.": "Confirm that SAM may close the windows holding a game session.",
    "Steam всё ещё отслеживает окно SAM. Закрытие окна не подтверждено, запуск ASF не отправлен.": "Steam still tracks a SAM window. Window closure is unconfirmed and ASF start was not sent.",
    "Сначала включите ASF IPC и сохраните настройки.": "Enable ASF IPC and save settings first.",
    "Не найден ASF рядом с SAM. Проверьте комплект ASF.": "Bundled ASF could not be found. Check the ASF installation.",
    "Файл конфигурации с таким именем уже существует; он не изменён.": "A configuration with that name already exists and was preserved.",
    "Это имя бота уже привязано к другому Steam-аккаунту.": "This bot name is already bound to another Steam account.",
    "Не удалось дождаться IPC ASF. Проверьте адрес, пароль и журнал ASF.": "ASF IPC did not become ready. Check the address, password and ASF log.",
    "Запрос Steam Guard изменился. Обновите статус.": "The Steam Guard request changed. Refresh the status.",
    "ASF не подтвердил код. Проверьте код и повторите попытку.": "ASF did not confirm the code. Check it before retrying.",
    "Ответ передан ASF. Ожидаем результат входа.": "Response sent to ASF. Waiting for the sign-in result.",
    "ASF принял код Steam Guard. Если бот остановлен, нажмите «Продолжить вход».": "ASF accepted the Steam Guard code. If the bot has stopped, select Continue sign-in.",
    "Сохраните эти настройки перед проверкой и созданием бота.": "Save these settings before checking or creating the bot.",
    "Сохраните изменения перед проверкой и запуском.": "Save changes before checking or starting ASF.",
    "Сохраните путь к ASF перед запуском.": "Save the ASF path before starting it.",
    "Запускаем бота. Если Steam запросит подтверждение входа, одобрите его в приложении Steam.": "Starting the bot. If Steam asks you to approve sign-in, confirm it in the Steam app.",
    "Выполняется…": "Working…",
    "Результат неизвестен. Проверьте статус ASF перед повтором команды.": "Result unknown. Check ASF status before repeating the command.",
    "Бот уже остановлен. Ожидание отменено.": "The bot is already stopped. Wait cancelled.",
    "Ожидание отменено. Бот ASF остановлен.": "Wait cancelled. The ASF bot has stopped.",
    "ASF подтвердил штатное завершение.": "ASF confirmed graceful shutdown.",
    "ASF не подтвердил штатное завершение.": "ASF did not confirm graceful shutdown.",
    "ASF подтвердил команду; завершение процесса ещё не подтверждено.": "ASF accepted the command. Process exit is still unconfirmed.",
    "Уже работает ASF из другого каталога. Завершите его перед входом из этой сборки.": "ASF is running from a different folder. Close it before signing in from this build.",
    "Для текущего аккаунта Steam не привязан бот ASF.": "No ASF bot is bound to this Steam account.",
    "Не удалось подтвердить запись данных входа ASF.": "Could not verify the saved ASF credentials.",
    "Предыдущий вход не подтверждён. Проверьте статус или остановите бота перед новой попыткой.": "The previous sign-in is unconfirmed. Check the status or stop the bot before retrying.",
    "Предыдущее переключение Steam не завершено. Проверьте состояние бота и выполните восстановление в настройках ASF.": "The previous Steam switch is incomplete. Check the bot status and use recovery in ASF settings.",
    "Steam ограничил частоту входа. Время снятия ограничения неизвестно. Бот остановлен.": "Steam rate-limited sign-ins. The end time is unknown. The bot has stopped.",
    "Steam ограничил частоту входа. Время снятия ограничения неизвестно. Остановку бота через IPC подтвердить не удалось.": "Steam rate-limited sign-ins. The end time and bot stop are unconfirmed.",
    "Во время запуска ASF записал ошибку входа Steam: ": "ASF logged a Steam sign-in error during startup: ",
    "Подключение бота не подтверждено. Если вы одобрили вход в Steam, проверьте статус ASF перед повторным запуском.": "The bot connection is unconfirmed. If you approved Steam sign-in, check ASF status before retrying.",
    "Укажите логин и пароль Steam в форме создания бота.": "Enter the Steam login and password in the bot setup form.",
    "ASF не смог зашифровать пароль. Конфигурация бота не создана.": "ASF could not encrypt the password. Bot setup was cancelled.",
    "ASF вернул пустой зашифрованный пароль. Конфигурация не создана.": "ASF returned an empty encrypted password. Bot setup was cancelled.",
    "Конфигурация сохранена. Перезапустите процесс ASF вручную, чтобы он загрузил бота, затем нажмите «Запустить бота».": "Configuration saved. Restart ASF to load the bot, then select Start bot.",
    "Неподдерживаемый тип ввода Steam Guard.": "Unsupported Steam Guard input type.",
    "Проверьте значение для Steam Guard.": "Check the Steam Guard input.",
    "Подтвердите работу ASF из текущей сборки перед передачей ввода.": "Confirm that ASF from this build is running before submitting input.",
    "ASF отслеживается.": "ASF monitoring is active.",
    "ASF уже отслеживается.": "ASF monitoring is already active.",
    "ASF уже запущен из SAM.": "ASF was already started by SAM.",
    "ASF уже запущен. Второй процесс не создан.": "ASF is already running. A second process was skipped.",
    "ASF запускается в фоне. Дождитесь готовности IPC и нажмите «Проверить подключение».": "ASF is starting in the background. Wait for IPC readiness or check the connection.",
    "Неверный локальный адрес IPC; ASF не остановлен.": "Invalid local IPC address. ASF is still running.",
    "Пароль IPC недоступен; ASF не остановлен.": "IPC password is unavailable. ASF is still running.",
    "Steam запущен, подключение недоступно": "Steam is running. The connection is unavailable.",
    "Операция остановлена пользователем.": "Operation stopped by user.",
    "Остановлено для переключения на фарм ASF.": "Stopped to switch to ASF farming.",
    "Пропущено при переключении с SAM на фарм ASF.": "Skipped to switch from SAM to ASF farming.",
    "Завершено после текущей операции для переключения на фарм ASF.": "Stopped after the current operation to switch to ASF farming."
  };

  function localizeBackendText(value) {
    const text = String(value == null ? '' : value);
    if (currentDict() !== I18N.english || !text) return text;
    if (Object.prototype.hasOwnProperty.call(EN_BACKEND_TEXT, text)) return EN_BACKEND_TEXT[text];
    for (const [prefix, translated] of Object.entries(EN_BACKEND_TEXT))
      if (prefix.endsWith(': ') && text.startsWith(prefix)) return translated + text.slice(prefix.length);

    let match = text.match(/^IPC: (.+) · Нет привязки бота$/);
    if (match) return 'IPC: ' + match[1] + ' · No bot binding';
    match = text.match(/^IPC ответил HTTP (\d+)\.$/);
    if (match) return 'IPC returned HTTP ' + match[1] + '.';
    match = text.match(/^ASF завершён \(PID (\d+), код (-?\d+)\)\. (SAM отправил|SAM не отправлял) запрос завершения\.(?: Ошибка входа в этом процессе: (.+)\.)?$/);
    if (match) return 'ASF exited (PID ' + match[1] + ', exit code ' + match[2] + '). ' +
      (match[3] === 'SAM отправил' ? 'SAM requested shutdown.' : 'SAM did not request shutdown.') +
      (match[4] ? ' Sign-in error in this process: ' + match[4] + '.' : '');
    match = text.match(/^ASF завершён \(PID (\d+), код (-?\d+)\)\. SAM отменил запуск до готовности IPC\.(?: Ошибка входа в этом процессе: (.+)\.)?$/);
    if (match) return 'ASF exited (PID ' + match[1] + ', exit code ' + match[2] + '). SAM cancelled startup before IPC was ready.' +
      (match[3] ? ' Sign-in error in this process: ' + match[3] + '.' : '');
    match = text.match(/^ASF завершён \(PID (\d+), код (-?\d+)\)\. SAM принудительно завершил свой процесс ASF после неподтверждённого штатного выхода\.(?: Ошибка входа в этом процессе: (.+)\.)?$/);
    if (match) return 'ASF exited (PID ' + match[1] + ', exit code ' + match[2] + '). SAM force-stopped its own ASF process after graceful shutdown was not confirmed.' +
      (match[3] ? ' Sign-in error in this process: ' + match[3] + '.' : '');
    const asfPatterns = [
      [/^ASF отклонил завершение \(HTTP (\d+)\)\.$/, 'ASF rejected shutdown (HTTP $1).'],
      [/^Запуск ASF отменён\. IPC ещё не был готов; процесс, запущенный SAM, завершён принудительно\. Во время первичной записи базы данных возможно повреждение файла; проверьте ASF при следующем запуске\.$/, 'ASF startup was cancelled. IPC was not ready, so SAM force-stopped only its own ASF process. A database write may have been interrupted; check ASF on its next start.'],
      [/^ASF не подтвердил штатный выход; принадлежащий SAM процесс завершён принудительно\. Если ASF записывал данные, проверьте его при следующем запуске\.$/, 'ASF did not confirm a graceful exit; SAM force-stopped only its own process. If ASF was writing data, check it on its next start.'],
      [/^ASF отклонил код подтверждения \(HTTP (\d+)\)\.$/, 'ASF rejected the confirmation code (HTTP $1).'],
      [/^Запуск ASF не подтверждён \((.+)\)\.$/, 'ASF startup is unconfirmed ($1).'],
      [/^Не удалось завершить настройку бота \((.+)\)\. Проверьте состояние ASF перед повтором\.$/, 'Bot setup could not finish ($1). Check ASF before retrying.'],
      [/^Настройки сохранены\. (.+)$/, null]
    ];
    for (const [pattern, translation] of asfPatterns) {
      if (pattern.test(text)) return translation ? text.replace(pattern, translation) : 'Settings saved. ' + localizeBackendText(text.match(pattern)[1]);
    }
    match = text.match(/^Выбрано: (\d+) достижений$/);
    if (match) return `Selected: ${match[1]} achievements`;
    match = text.match(/^Выбрано: (\d+) • Мгновенно$/);
    if (match) return `Selected: ${match[1]} · Immediately`;
    match = text.match(/^Выбрано: (\d+) • (.+)$/);
    if (match) return `Selected: ${match[1]} · ${match[2].replace(/сек/g, 'sec').replace(/мин/g, 'min').replace(/ч/g, 'h').replace(/финиш/g, 'ends')}`;
    match = text.match(/^В очереди • (Сегодня|Завтра) в (.+)$/);
    if (match) return `Queued · ${match[1] === 'Сегодня' ? 'Today' : 'Tomorrow'} at ${match[2]}`;
    match = text.match(/^В работе: (.+) — через (.+)$/);
    if (match) return `In progress: ${match[1]} — in ${match[2]}`;
    match = text.match(/^В очереди: (\d+)$/);
    if (match) return `Queued: ${match[1]}`;
    match = text.match(/^Пресет применён \((\d+)\)\.$/);
    if (match) return `Preset applied to ${match[1]} selected achievements.`;
    match = text.match(/^Открыто окно игры \(AppID (\d+)\)\.$/);
    if (match) return `Opened game window (AppID ${match[1]}).`;
    match = text.match(/^Очередь выполнена \((\d+)\)\.$/);
    if (match) return `Queue completed (${match[1]} achievements).`;
    match = text.match(/^Синхронизировано игр: (\d+)$/);
    if (match) return `Games synced: ${match[1]}`;
    match = text.match(/^Цепочка завершена\. Ошибок: (\d+)\. Можно повторить неудачную задачу\.$/);
    if (match) return `Chain complete. Failed tasks: ${match[1]}. You can retry failed tasks.`;
    match = text.match(/^Расписание (сохранено|загружено|удалено): (.+)$/);
    if (match) return `Schedule ${({ сохранено: 'saved', загружено: 'loaded', удалено: 'deleted' })[match[1]]}: ${match[2]}`;
    match = text.match(/^Задач добавлено в цепочку: (\d+)$/);
    if (match) return `Added ${match[1]} plans to the chain.`;
    match = text.match(/^Загружено достижений: (\d+)$/);
    if (match) return `Achievements loaded: ${match[1]}`;
    match = text.match(/^Закрыто достижений: (\d+) из (\d+)$/);
    if (match) return `Achievements locked: ${match[1]} of ${match[2]}`;
    match = text.match(/^Не удалось загрузить планов: (\d+)$/);
    if (match) return `Could not load ${match[1]} plans.`;
    match = text.match(/^Steam подключён • (.+)$/);
    if (match) return `Steam connected · ${match[1]}`;
    match = text.match(/^Подключение к игре \(AppID (\d+)\)\.\.\.$/);
    if (match) return `Connecting to game (AppID ${match[1]})...`;
    match = text.match(/^Проверка игр Steam: (.+)\.\.\.$/);
    if (match) return `Checking Steam games: ${match[1]}...`;
    match = text.match(/^Библиотека обновлена \((\d+) игр\)$/);
    if (match) return `Library updated (${match[1]} games)`;
    match = text.match(/^Успешно обработано достижений: (\d+)\. Steamworks принял изменения к сохранению\.$/);
    if (match) return `Achievements processed: ${match[1]}. Steamworks accepted the changes for saving.`;
    match = text.match(/^Steamworks отклонил изменение (\d+) достижений; сохранённое состояние может быть частичным\.$/);
    if (match) return `Steamworks rejected ${match[1]} achievement changes; saved progress may be partial.`;
    match = text.match(/^Не удалось запустить окно SAM для AppID (\d+)\.$/);
    if (match) return `Could not launch the SAM window for AppID ${match[1]}.`;
    match = text.match(/^Не удалось обработать (\d+) достижений\.$/);
    if (match) return `Could not process ${match[1]} achievements.`;
    return text;
  }

  function send(command, extra = {}) {
    if (window.chrome && window.chrome.webview) {
      window.chrome.webview.postMessage(Object.assign({ command }, extra));
    }
  }

  function toast(kind, text) {
    const stack = $('toast-stack');
    if (!stack) return;
    const el = document.createElement('div');
    el.className = `toast ${kind || 'info'}`;
    el.dataset.message = text;
    el.textContent = localizeBackendText(text);
    stack.appendChild(el);
    setTimeout(() => { el.style.opacity = '0'; setTimeout(() => el.remove(), 220); }, 3600);
  }

  let modalResolve = null;
  let modalText = null;
  function renderModalText() {
    if (!modalText) return;
    const dict = currentDict();
    const [title, body, confirm] = modalText(dict);
    $('modal-title').textContent = title;
    $('modal-text').textContent = body;
    $('modal-ok').textContent = confirm || dict.modalOk;
  }
  function confirmModal(translate, requireAcknowledgement = false, showBulkNotificationGuide = false) {
    return new Promise(resolve => {
      modalResolve = resolve;
      modalText = translate;
      renderModalText();
      $('modal-ack-wrap').hidden = !requireAcknowledgement;
      $('bulk-notification-guide').hidden = !showBulkNotificationGuide;
      $('bulk-notification-guide').querySelector('details').open = false;
      $('modal-ack').checked = false;
      $('modal-ok').disabled = Boolean(requireAcknowledgement);
      $('confirm-modal').hidden = false;
    });
  }
  function closeModal(ok) {
    modalText = null;
    $('confirm-modal').hidden = true;
    $('modal-ack-wrap').hidden = true;
    $('bulk-notification-guide').hidden = true;
    $('bulk-notification-guide').querySelector('details').open = false;
    $('modal-ack').checked = false;
    $('modal-ok').disabled = false;
    if (modalResolve) { const fn = modalResolve; modalResolve = null; fn(ok); }
  }

  function setPage(p) {
    if (!document.getElementById(`view-${p}`)) return;
    if (p === 'library' && state.shell.isGameMode) return;
    if (p === 'asf' && state.shell.isGameMode) return;
    if (p === 'gametime' && state.shell.isGameMode) return;
    closeLibraryMenu();
    if (state.page === 'asf' && p !== 'asf') clearAsfSecrets();
    state.page = p;
    document.querySelectorAll('.nav-btn[data-page]').forEach(b => b.classList.toggle('active', b.dataset.page === p));
    document.querySelectorAll('.view').forEach(v => v.classList.toggle('active', v.id === `view-${p}`));
    $('main-scroll').scrollTop = 0;
    if (p === 'asf') {
      renderFarmDashboard();
      requestAsf('asfLoad');
    }
    if (p === 'gametime') send('gameTimeLoad');
  }

  function applyI18n(lang) {
    const dict = I18N[lang] || I18N.russian;
    document.documentElement.lang = lang === 'english' ? 'en' : 'ru';
    document.querySelectorAll('[data-i18n]').forEach(el => {
      const k = el.getAttribute('data-i18n');
      if (dict[k]) el.textContent = dict[k];
    });
    document.querySelectorAll('[data-i18n-placeholder]').forEach(el => {
      const k = el.getAttribute('data-i18n-placeholder');
      if (dict[k]) el.placeholder = dict[k];
    });
    document.querySelectorAll('[data-i18n-label]').forEach(el => {
      const k = el.getAttribute('data-i18n-label');
      if (dict[k]) el.setAttribute('aria-label', dict[k]);
    });
    document.querySelectorAll('[data-i18n-title]').forEach(el => {
      const k = el.getAttribute('data-i18n-title');
      if (dict[k]) el.title = dict[k];
    });
  }

  let displayedLanguage;
  function applyThemeSettings(s) {
    if (!s) return false;
    const root = document.documentElement;
    const lang = s.language === 'english' ? 'english' : 'russian';
    const theme = s.bgTheme || 'midnight';
    root.dataset.theme = theme;
    root.dataset.density = 'normal';
    root.style.setProperty('--r-card', '14px');
    root.style.setProperty('--r-ctrl', '10px');
    root.style.setProperty('--font', s.fontFamily || 'Segoe UI, system-ui, -apple-system, sans-serif');

    document.querySelectorAll('.theme-swatch').forEach(b => b.classList.toggle('active', b.dataset.theme === theme));
    if ($('set-lang')) $('set-lang').value = lang;
    if (displayedLanguage === lang) return false;
    displayedLanguage = lang;
    applyI18n(lang);
    return true;
  }

  function renderNavigationMode() {
    const isGame = Boolean(state.shell.isGameMode);
    $('nav-btn-asf').hidden = isGame;
    $('nav-btn-achievements').hidden = !isGame;
    $('nav-btn-library').hidden = isGame;
    $('nav-btn-chains').hidden = false;
    $('nav-btn-settings').hidden = false;
    $('nav-btn-faq').hidden = false;
  }

  function renderShell() {
    const sh = state.shell;
    renderNavigationMode();
    const languageChanged = applyThemeSettings(sh.settings);

    updateGameAccess();
    const steamCard = $('steam-card');
    const isOnline = Boolean(sh.steamConnected);
    const isScanning = !isOnline && Boolean(sh.steamScanning);
    steamCard.classList.toggle('online', isOnline);
    steamCard.classList.toggle('scanning', isScanning);
    $('steam-name').textContent = isOnline ? String(sh.persona || 'Steam').replace(/^Steam Community\s*::\s*/i, '') : 'Steam';

    const avatar = $('steam-avatar');
    if (isOnline && sh.personaAvatar) {
      avatar.src = sh.personaAvatar;
      avatar.hidden = false;
    } else {
      avatar.removeAttribute('src');
      avatar.hidden = true;
    }

    const libBadge = $('nav-lib-badge');
    libBadge.textContent = sh.totalGames || 0;
    libBadge.hidden = sh.isGameMode || !(sh.totalGames > 0);

    const achBadge = $('nav-ach-badge');
    achBadge.textContent = sh.totalAch || 0;
    achBadge.hidden = !sh.isGameMode || !(sh.totalAch > 0);

    if (sh.status) $('footer-status').textContent = localizeBackendText(sh.status);
    if (sh.version) $('about-ver').textContent = sh.version;
    if (sh.appLocalDir) $('about-dir').textContent = sh.appLocalDir;

    $('ach-hub-state').hidden = Boolean(sh.isGameMode);
    $('ach-game-state').hidden = !sh.isGameMode;

    if (sh.isGameMode && !state.autoSwitchedToGame) {
      state.autoSwitchedToGame = true;
      setPage('achievements');
    }

    renderChain();
    const chBadge = $('ach-chain-badge');
    if (sh.chainIndex >= 0 && sh.chainTotal > 0) {
      chBadge.textContent = `${currentDict().chainBadge} ${sh.chainIndex + 1}/${sh.chainTotal}`;
      chBadge.hidden = false;
    } else chBadge.hidden = true;
    if (languageChanged) refreshLocalizedContent();
  }

  function refreshLocalizedContent() {
    const scroll = $('main-scroll');
    const scrollTop = scroll.scrollTop;
    renderLibrary();
    renderBulkQueue();
    if (state.shell.isGameMode) renderAchievements();
    $('plan-summary').textContent = localizeBackendText(state.planSummary || 'Выбрано: 0 достижений');
    $('btn-run-sched-label').textContent = $('btn-run-sched').classList.contains('running')
      ? currentDict().btnStopSched : currentDict().btnRunSched;
    renderSteamActivity();
    renderAsfAccount();
    renderAsfLiveStatus();
    renderFarmDashboard();
    renderAsfStatus();
    updateAsfButtons();
    renderModalText();
    document.querySelectorAll('.toast[data-message]').forEach(el => { el.textContent = localizeBackendText(el.dataset.message); });
    scroll.scrollTop = scrollTop;
  }

  function timestampValue(value) {
    if (value == null) return null;
    const text = String(value);
    const time = text.startsWith('/Date(') && text.endsWith(')/')
      ? Number(text.slice(6, -2)) : Date.parse(text);
    return Number.isFinite(time) ? time : null;
  }

  function updateGameAccess() {
    const sh = state.shell;
    const dict = currentDict();
    const reason = !sh.isGameMode ? '' : sh.gameAccountInvalid ? dict.gameAccountChanged
      : sh.gameAccess === false ? dict.gameNoAccess : sh.noGameAchievements ? dict.gameNoAchievements : '';
    const note = $('game-access-note');
    note.textContent = reason;
    note.hidden = !reason;
    for (const id of ['btn-run-sched', 'btn-lock-selected', 'btn-reset-all', 'btn-refresh-game-stats'])
      $(id).disabled = Boolean(reason) && !(id === 'btn-run-sched' && $(id).classList.contains('running'));
  }

  const libraryPageSize = 60;
  const libraryPreferencesKey = 'sam.library.preferences';
  let libraryFavorites = new Set();
  let libraryFavoriteAccount = '';
  let libraryMenu = null;
  let libraryProjection = null;
  let libraryIndex = new Map();
  let librarySearchTimer;

  function readLibraryStorage(key, fallback) {
    try { return JSON.parse(localStorage.getItem(key)) ?? fallback; }
    catch { return fallback; }
  }

  function writeLibraryStorage(key, value) {
    try { localStorage.setItem(key, JSON.stringify(value)); return true; }
    catch { toast('error', currentDict().libStorageError); return false; }
  }

  function initializeLibraryPreferences() {
    const saved = readLibraryStorage(libraryPreferencesKey, {});
    if (['all', 'installed', 'favorites'].includes(saved.filter)) state.libFilter = saved.filter;
    if (['installed', 'name', 'time', 'recent'].includes(saved.sort)) state.libSort = saved.sort;
    if (['poster', 'tile', 'list'].includes(saved.view)) state.libView = saved.view;
    if (Number.isInteger(saved.size) && saved.size >= 1 && saved.size <= 5)
      state.libSize = saved.size <= 2 ? 1 : saved.size === 3 ? 3 : 5;
    $('lib-sort').value = state.libSort;
  }

  function saveLibraryPreferences() {
    writeLibraryStorage(libraryPreferencesKey, {
      filter: state.libFilter, sort: state.libSort, view: state.libView, size: state.libSize
    });
  }

  function updateLibraryFavoriteAccount() {
    const id = String(state.shell.steamId || '');
    const account = /^\d{17}$/.test(id) && id === String(state.shell.dataAccount || '') ? id : '';
    if (account === libraryFavoriteAccount) return false;
    libraryFavoriteAccount = account;
    const saved = account ? readLibraryStorage('sam.library.favorites.' + account, []) : [];
    libraryFavorites = new Set(Array.isArray(saved) ? saved.filter(id => Number.isInteger(id) && id > 0) : []);
    return true;
  }

  function setLibraryItems(items) {
    const games = items.filter(game => Number.isInteger(game?.appId) && game.appId > 0);
    // Selection replies can carry the full library. Keep the sorted projection for checkbox-only changes.
    const metadataChanged = games.length !== state.library.length || games.some((game, i) => {
      const before = state.library[i];
      return game.appId !== before.appId || game.name !== before.name || game.isInstalled !== before.isInstalled ||
        game.playtimeMinutes !== before.playtimeMinutes || game.lastPlayed !== before.lastPlayed;
    });
    if (metadataChanged) libraryProjection = null;
    state.library = games;
    libraryIndex = new Map(games.map(game => [game.appId, game]));
  }

  function filteredLibrary() {
    const q = state.libSearch.trim().toLowerCase();
    const key = JSON.stringify([q, state.libFilter, state.libSort, document.documentElement.lang]);
    if (libraryProjection?.key === key && libraryProjection.favorites === libraryFavorites)
      return libraryProjection.ids;
    const list = state.library.filter(g => {
      if (state.libFilter === 'installed' && !g.isInstalled) return false;
      if (state.libFilter === 'favorites' && !libraryFavorites.has(g.appId)) return false;
      if (q && !(String(g.name || '').toLowerCase().includes(q) || String(g.appId).includes(q))) return false;
      return true;
    });
    const collator = new Intl.Collator(document.documentElement.lang, { numeric: true, sensitivity: 'base' });
    const alphabetical = (a, b) => collator.compare(a.name || '', b.name || '') || a.appId - b.appId;
    const value = state.libSort === 'time' ? g => g.playtimeMinutes ?? -Infinity
      : state.libSort === 'recent' ? g => timestampValue(g.lastPlayed) ?? -Infinity
      : state.libSort === 'installed' ? g => Number(g.isInstalled) : null;
    if (value) {
      const values = new Map(list.map(g => [g.appId, value(g)]));
      list.sort((a, b) => values.get(b.appId) - values.get(a.appId) || alphabetical(a, b));
    } else list.sort(alphabetical);
    libraryProjection = { key, favorites: libraryFavorites, ids: list.map(game => game.appId) };
    return libraryProjection.ids;
  }

  function gameDetails(g) {
    const dict = currentDict();
    const lastPlayed = timestampValue(g.lastPlayed);
    return ['AppID ' + g.appId, g.isOwned ? dict.gameOwned : dict.gameCached,
      lastPlayed === null ? '' : new Date(lastPlayed).toLocaleDateString(document.documentElement.lang)].filter(Boolean).join(' · ');
  }

  function createLibraryCard(game, signature) {
    const dict = currentDict();
    const id = game.appId;
    const name = game.name || 'AppID ' + id;
    const hours = game.playtimeMinutes == null ? dict.libPlaytimeUnknown
      : (game.playtimeMinutes / 60).toLocaleString(document.documentElement.lang, { maximumFractionDigits: 1 }) + ' ' + dict.gameHours;
    const card = document.createElement('article');
    card.className = 'game-card-shell card';
    card.dataset.appId = id;
    card.dataset.signature = signature;
    card.innerHTML = `
      <button class="game-card" type="button" data-library-open="${id}" title="${esc(gameDetails(game))}">
        <span class="game-cover-wrap"><span class="game-cover-fallback" aria-hidden="true">▦</span></span>
        <span class="game-meta"><strong>${esc(name)}</strong><small>${esc(hours)}</small>
          ${game.isInstalled ? `<span class="library-installed"><span aria-hidden="true">●</span> ${esc(dict.gameInstalled)}</span>` : ''}</span>
      </button>
      <button class="btn-soft library-game-more" type="button" data-library-menu="${id}" aria-haspopup="menu"
        aria-expanded="false" aria-label="${esc(dict.libGameMenu.replace('{name}', name))}">⋯</button>
      <label class="game-select" hidden><input type="checkbox" data-game-check="${id}" aria-label="${esc(dict.bulkSelectGame + ' · ' + name)}"></label>`;
    const mode = state.libView;
    if (mode !== 'list') {
      const cover = document.createElement('img');
      cover.loading = 'lazy';
      cover.decoding = 'async';
      cover.alt = '';
      cover.addEventListener('error', () => {
        if (!cover.isConnected) return;
        if (mode === 'poster' && !cover.classList.contains('library-cover-landscape')) {
          cover.classList.add('library-cover-landscape');
          cover.src = coverUrl(id);
        } else cover.remove();
      });
      cover.src = mode === 'poster'
        ? `https://cdn.cloudflare.steamstatic.com/steam/apps/${id}/library_600x900.jpg` : coverUrl(id);
      card.querySelector('.game-cover-wrap').append(cover);
    }
    return card;
  }

  function renderLibrary() {
    const dict = currentDict();
    const number = value => value.toLocaleString(document.documentElement.lang);
    const list = filteredLibrary();
    state.libPage = Math.max(0, Math.min(state.libPage, Math.ceil(list.length / libraryPageSize) - 1));
    const start = state.libPage * libraryPageSize;
    const slice = list.slice(start, start + libraryPageSize);
    const grid = $('lib-grid');
    grid.dataset.mode = state.libView;
    grid.dataset.selecting = String(state.libSelecting);
    grid.style.setProperty('--lib-card-width', (state.libView === 'poster' ? 100 + state.libSize * 16 : 148 + state.libSize * 24) + 'px');
    grid.style.setProperty('--lib-row-height', (38 + state.libSize * 6) + 'px');
    const rendered = new Map(Array.from(grid.children, card => [Number(card.dataset.appId), card]));
    const wanted = new Set(slice);
    for (const [id, card] of rendered) {
      if (wanted.has(id)) continue;
      if (libraryMenu?.appId === id) closeLibraryMenu();
      card.remove();
    }
    let position = grid.firstElementChild;
    for (const id of slice) {
      const game = libraryIndex.get(id);
      const signature = JSON.stringify([state.libView, document.documentElement.lang, game.name,
        game.isInstalled, game.isOwned, game.playtimeMinutes, game.lastPlayed]);
      let card = rendered.get(id);
      if (!card || card.dataset.signature !== signature) {
        const next = createLibraryCard(game, signature);
        if (libraryMenu?.appId === id) closeLibraryMenu();
        if (card === position) position = card?.nextElementSibling || null;
        card?.remove();
        card = next;
      }
      if (card !== position) grid.insertBefore(card, position);
      position = card.nextElementSibling;
      card.classList.toggle('is-favorite', libraryFavorites.has(id));
      const check = card.querySelector('[data-game-check]');
      check.checked = Boolean(game.isBulkSelected);
      check.disabled = !game.isOwned;
      check.parentElement.hidden = !state.libSelecting;
    }
    $('lib-count').textContent = dict.libCount.replace('{total}', number(state.library.length))
      .replace('{installed}', number(state.library.filter(g => g.isInstalled).length));
    const selectedCount = state.library.filter(g => g.isBulkSelected).length;
    $('lib-bulk-actions').hidden = !state.libSelecting || selectedCount === 0;
    $('bulk-selection-count').textContent = dict.bulkSelectionCount.replace('{count}', number(selectedCount));
    $('btn-select-all-games').hidden = !state.libSelecting;
    $('btn-select-all-games').disabled = !state.library.some(game => game.isOwned);
    $('lib-select-mode').setAttribute('aria-pressed', String(state.libSelecting));
    $('lib-select-mode').textContent = state.libSelecting ? dict.libExitSelection : dict.libSelect;
    document.querySelectorAll('[data-lib-filter],[data-lib-view],[data-lib-size]').forEach(button => {
      const { libFilter, libView, libSize } = button.dataset;
      const active = libFilter === state.libFilter || libView === state.libView || Number(libSize) === state.libSize;
      button.classList.toggle('active', active);
      button.setAttribute('aria-pressed', String(active));
      if (libView || libSize) button.title = dict[button.dataset.i18nLabel];
    });
    $('lib-empty').hidden = list.length > 0;
    $('lib-empty').querySelector('p').textContent = state.libFilter === 'favorites'
      ? libraryFavoriteAccount ? dict.libFavoritesEmpty : dict.libFavoriteLogin : dict.libEmptyDesc;
    $('lib-pagination').hidden = list.length <= libraryPageSize;
    $('lib-previous').disabled = start === 0;
    $('lib-next').disabled = start + libraryPageSize >= list.length;
    $('lib-page-count').textContent = dict.libPageCount.replace('{from}', number(start + 1))
      .replace('{to}', number(start + slice.length)).replace('{total}', number(list.length));
  }

  function closeLibraryMenu(restoreFocus = false) {
    if (!libraryMenu) return;
    const { anchor } = libraryMenu;
    libraryMenu = null;
    $('lib-game-menu').hidden = true;
    anchor.setAttribute('aria-expanded', 'false');
    if (restoreFocus && anchor.isConnected) anchor.focus({ preventScroll: true });
  }

  function openLibraryMenu(card, point) {
    const game = libraryIndex.get(Number(card.dataset.appId));
    if (!game) return;
    closeLibraryMenu();
    const dict = currentDict();
    const anchor = card.querySelector('[data-library-menu]');
    const menu = $('lib-game-menu');
    libraryMenu = { appId: game.appId, account: libraryFavoriteAccount, anchor };
    $('lib-menu-details').textContent = gameDetails(game);
    $('lib-menu-favorite').textContent = libraryFavorites.has(game.appId) ? dict.libRemoveFavorite : dict.libAddFavorite;
    $('lib-menu-favorite').disabled = !libraryFavoriteAccount;
    $('lib-menu-favorite').title = libraryFavoriteAccount ? '' : dict.libFavoriteLogin;
    $('lib-menu-select').disabled = !game.isOwned || !libraryFavoriteAccount;
    anchor.setAttribute('aria-expanded', 'true');
    menu.hidden = false;
    const rect = anchor.getBoundingClientRect();
    menu.style.left = Math.max(8, Math.min(point?.x ?? rect.right, window.innerWidth - menu.offsetWidth - 8)) + 'px';
    menu.style.top = Math.max(8, Math.min(point?.y ?? rect.bottom, window.innerHeight - menu.offsetHeight - 8)) + 'px';
    $('lib-menu-open').focus({ preventScroll: true });
  }

  function useLibraryMenu(action) {
    const entry = libraryMenu;
    if (!entry || entry.account !== libraryFavoriteAccount) return;
    const game = libraryIndex.get(entry.appId);
    closeLibraryMenu(true);
    if (!game) return;
    if (action === 'open') send('openGame', { appId: game.appId });
    else if (action === 'select' && entry.account && game.isOwned) {
      state.libSelecting = true;
      renderLibrary();
      send('selectLibraryGame', { appId: game.appId, selected: true });
    } else if (action === 'favorite' && entry.account) {
      const next = new Set(libraryFavorites);
      if (!next.delete(game.appId)) next.add(game.appId);
      if (!writeLibraryStorage('sam.library.favorites.' + entry.account, [...next])) return;
      libraryFavorites = next;
      renderLibrary();
      if (!entry.anchor.isConnected) $('lib-search').focus({ preventScroll: true });
    }
  }

  function renderBulkQueue(data) {
    if (data) state.bulk = data;
    const q = state.bulk || { status: 'idle', results: [] };
    $('bulk-progress').hidden = !(q.total > 0);
    if (!(q.total > 0)) return;
    const dict = currentDict();
    const statusKey = ({ idle: 'bulkStatusIdle', running: 'bulkStatusRunning', pausing: 'bulkStatusPausing', paused: 'bulkStatusPaused', stopped: 'bulkStatusStopped', completed: 'bulkStatusCompleted' })[q.status] || 'bulkStatusIdle';
    $('bulk-operation').textContent = q.operation === 'reset' ? dict.bulkOperationReset : dict.bulkOperationUnlock;
    const workerKey = q.workerStatus ? `bulkWorker${q.workerStatus.charAt(0).toUpperCase()}${q.workerStatus.slice(1)}` : '';
    const finished = Math.max(0, q.total - (q.remaining || 0));
    const progress = q.currentIndex >= 0 ? Math.min(q.total, q.currentIndex + 1) : finished;
    $('bulk-status').textContent = dict[statusKey];
    $('bulk-progress-count').textContent = `${progress} / ${q.total}`;
    $('bulk-current-game').textContent = q.gameName || '—';
    $('bulk-current-appid').textContent = q.appId ? `AppID ${q.appId}` : 'AppID —';
    $('bulk-worker-status').textContent = dict[workerKey] || localizeBackendText(q.workerStatus || '—');
    $('bulk-progress-bar').style.width = `${q.total ? (progress / q.total * 100).toFixed(1) : 0}%`;
    $('bulk-count-done').textContent = q.succeeded || 0;
    $('bulk-count-skipped').textContent = q.skipped || 0;
    $('bulk-count-errors').textContent = q.errors || 0;
    $('bulk-count-stats').textContent = q.statsUnavailable || 0;
    $('bulk-count-save').textContent = q.saveFailed || 0;
    $('bulk-count-remaining').textContent = q.remaining || 0;
    $('btn-bulk-pause').disabled = q.status !== 'running';
    $('btn-bulk-resume').disabled = q.status !== 'paused';
    const problems = (q.results || []).filter(r => ['skipped', 'error', 'statsUnavailable', 'saveFailed'].includes(r.status));
    $('bulk-results').innerHTML = problems.length
      ? problems.map(r => `<div class="bulk-result-row"><strong>${esc(r.gameName || '—')} · AppID ${r.appId}</strong><span>${esc(dict[`bulkResult${r.status.charAt(0).toUpperCase()}${r.status.slice(1)}`] || r.status)}</span><small>${esc(localizeBackendText(r.reason || ''))}</small></div>`).join('')
      : `<small class="muted">${esc(dict.bulkReportEmpty)}</small>`;
  }

  function statusBadgeHtml(kind, text) {
    const map = { unlocked: 'green', queued: 'blue', countdown: 'amber', error: 'red', locked: 'slate', unknown: 'amber' };
    return `<span class="badge ${map[kind] || 'slate'}">${esc(localizeBackendText(text))}</span>`;
  }

  function achievementStateKnown(item) {
    return item && item.stateKnown !== false && item.isUnlocked != null;
  }

  function renderAchievements(payload) {
    const tbody = $('ach-tbody');
    if (!tbody) return;
    const focusedInput = document.activeElement;
    const activeTimeInput = focusedInput && tbody.contains(focusedInput)
      && (focusedInput.dataset.delay || focusedInput.dataset.exact) ? {
        apiName: focusedInput.dataset.delay || focusedInput.dataset.exact,
        kind: focusedInput.dataset.delay ? 'delay' : 'exact',
        value: focusedInput.value,
        committedValue: focusedInput.dataset.committedValue,
        selectionStart: focusedInput.selectionStart,
        selectionEnd: focusedInput.selectionEnd
      } : null;
    if (activeTimeInput)
      state.timeInputDrafts.set(`${activeTimeInput.kind}:${activeTimeInput.apiName}`, activeTimeInput.value);

    if (payload) {
      acknowledgeTimeInputDrafts(payload.items || []);
      state.achAppId = payload.appId || 0;
      state.achievements = payload.items || [];
      $('ach-appid-badge').textContent = `AppID ${state.achAppId}`;
      $('ach-game-title').textContent = payload.gameName || `App ${state.achAppId}`;
      $('ach-game-cover').src = coverUrl(state.achAppId);
      $('ach-schema-warn').hidden = !payload.schemaMissing;
      if (payload.schemaPath) $('ach-schema-path').textContent = payload.schemaPath;
      state.planSummary = payload.summary;
      $('plan-summary').textContent = localizeBackendText(payload.summary || 'Выбрано: 0 достижений');
      updateAchCounters();
    }

    const q = state.achSearch.trim().toLowerCase();
    const maskGlobal = true;
    const dict = currentDict();

    const visible = state.achievements.filter(x => {
      const known = achievementStateKnown(x);
      if (state.achFilter === 'locked' && (!known || x.isUnlocked)) return false;
      if (state.achFilter === 'unlocked' && (!known || !x.isUnlocked)) return false;
      if (state.achFilter === 'hidden' && !x.isHidden) return false;
      if (q) {
        const masked = x.isHidden && !x.isUnlocked && maskGlobal && !x.isSpoilerRevealed;
        const hay = masked ? dict.hiddenAchievement.toLowerCase() : `${x.name || ''} ${x.description || ''} ${x.apiName || ''}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      return true;
    });

    $('ach-empty').hidden = visible.length > 0;
    tbody.innerHTML = visible.map(x => {
      const known = achievementStateKnown(x);
      const unlocked = known && x.isUnlocked;
      const masked = x.isHidden && !x.isUnlocked && maskGlobal && !x.isSpoilerRevealed;
      const hash = unlocked ? (x.iconUnlockedHash || x.iconLockedHash) : (x.iconLockedHash || x.iconUnlockedHash);
      const imgUrl = !masked ? achIconUrl(state.achAppId, hash) : '';
      const rarity = x.globalPercent != null ? `<span class="badge blue">${Number(x.globalPercent).toFixed(1)}%</span>` : '';
      const hidBadge = x.isHidden ? `<span class="badge amber">${esc(dict.hiddenBadge)}</span>` : '';
      const eyeBtn = (x.isHidden && !unlocked && maskGlobal)
        ? `<button class="eye-btn" type="button" data-eye="${esc(x.apiName)}">${x.isSpoilerRevealed ? esc(dict.spoilerHide) : esc(dict.spoilerShow)}</button>` : '';
      const safeId = esc(x.apiName);
      const delayValue = state.timeInputDrafts.get(`delay:${x.apiName}`) ?? x.delayText ?? '00:15';
      const exactValue = state.timeInputDrafts.get(`exact:${x.apiName}`) ?? x.exactTime ?? '';
      const delayInvalid = !isValidDelay(delayValue);
      const exactInvalid = !isValidExactTime(exactValue);

      return `<tr class="${unlocked ? 'is-unlocked' : ''}" data-api="${safeId}">` +
        `<td class="col-chk"><input type="checkbox" data-chk="${safeId}" ${x.isSelected ? 'checked' : ''} ${!known ? 'disabled' : ''}></td>` +
        `<td class="col-idx" data-cell="q">${esc(x.queueOrder || '—')}</td>` +
        `<td class="col-icon"><div class="ach-icon-box" data-cell="icon">${imgUrl ? `<img loading="lazy" src="${imgUrl}" alt="">` : (masked ? '<span>?</span>' : '')}</div></td>` +
        `<td><div class="ach-title-line"><strong>${esc(masked ? dict.hiddenAchievementTitle : x.name)}</strong>${rarity}${hidBadge}${eyeBtn}</div>` +
        `<div class="ach-desc">${esc(masked ? dict.spoilerHelp : (x.description || x.apiName))}</div></td>` +
        `<td class="col-delay"><input class="tbl-input" type="text" inputmode="text" autocomplete="off" data-delay="${safeId}" aria-invalid="${delayInvalid}" value="${esc(delayValue)}" placeholder="${esc(dict.schedulerDelayPlaceholder)}" title="${esc(dict.schedulerDelayHelp)}" ${!known || unlocked ? 'disabled' : ''}></td>` +
        `<td class="col-exact"><input class="tbl-input" type="text" inputmode="text" autocomplete="off" data-exact="${safeId}" aria-invalid="${exactInvalid}" value="${esc(exactValue)}" placeholder="${esc(dict.schedulerExactPlaceholder)}" title="${esc(dict.schedulerExactHelp)}" ${!known || unlocked ? 'disabled' : ''}></td>` +
        `<td class="col-move"><div class="move-btns"><button class="icon-btn" type="button" data-move="${safeId}" data-dir="-1">↑</button><button class="icon-btn" type="button" data-move="${safeId}" data-dir="1">↓</button></div></td>` +
        `<td class="col-status" data-cell="status">${statusBadgeHtml(x.statusKind, x.status)}</td></tr>`;
    }).join('');

    if (activeTimeInput) {
      const replacement = Array.from(tbody.querySelectorAll('[data-delay], [data-exact]')).find(input =>
        input.dataset[activeTimeInput.kind] === activeTimeInput.apiName);
      if (replacement) {
        replacement.value = activeTimeInput.value;
        replacement.focus({ preventScroll: true });
        if (activeTimeInput.committedValue != null)
          replacement.dataset.committedValue = activeTimeInput.committedValue;
        if (activeTimeInput.selectionStart != null)
          replacement.setSelectionRange(activeTimeInput.selectionStart, activeTimeInput.selectionEnd);
      }
    }
  }

  function updateAchCounters() {
    const total = state.achievements.length;
    const knownItems = state.achievements.filter(achievementStateKnown);
    const unlocked = knownItems.filter(x => x.isUnlocked).length;
    const unknown = total - knownItems.length;
    const hidden = state.achievements.filter(x => x.isHidden).length;
    $('ach-stat-total').textContent = total;
    $('ach-stat-unlocked').textContent = unlocked;
    $('ach-stat-locked').textContent = unknown ? `${knownItems.length - unlocked} + ?` : total - unlocked;
    $('ach-stat-hidden').textContent = hidden;
    $('ach-game-prog-bar').style.width = total > 0 && unknown === 0 ? `${(unlocked / total * 100).toFixed(1)}%` : '0%';
    $('ach-game-prog-bar').title = unknown ? `${unknown} ${currentDict().achievementsUnavailable || 'achievement states unavailable'}` : '';
  }

  function applyTimelineDelta(data) {
    if (data.summary != null) {
      state.planSummary = data.summary;
      $('plan-summary').textContent = localizeBackendText(data.summary);
    }
    const tbody = $('ach-tbody');
    if (!tbody) return;
    const map = new Map();
    (data.rows || []).forEach(r => map.set(r.apiName, r));
    state.achievements.forEach(a => {
      const r = map.get(a.apiName);
      if (!r) return;
      Object.assign(a, r);
      const tr = tbody.querySelector(`tr[data-api="${CSS.escape(a.apiName)}"]`);
      if (!tr) return;
      const chk = tr.querySelector('[data-chk]');
      const known = achievementStateKnown(a);
      if (chk) { chk.checked = Boolean(r.isSelected); chk.disabled = !known; }
      const q = tr.querySelector('[data-cell="q"]');
      if (q) q.textContent = r.queueOrder || '—';
      const st = tr.querySelector('[data-cell="status"]');
      if (st) st.innerHTML = statusBadgeHtml(r.statusKind, r.status);
      const delayKey = `delay:${a.apiName}`;
      const delayDraft = state.timeInputDrafts.get(delayKey);
      const delayDraftSeconds = delaySeconds(delayDraft);
      const serverDelaySeconds = delaySeconds(r.delayText || '00:15');
      if (state.timeInputDrafts.has(delayKey) && delayDraftSeconds !== null
        && delayDraftSeconds === serverDelaySeconds)
        state.timeInputDrafts.delete(delayKey);
      const d = tr.querySelector('[data-delay]');
      if (d) d.disabled = !known || Boolean(a.isUnlocked);
      if (d && document.activeElement !== d && !state.timeInputDrafts.has(delayKey))
        d.value = r.delayText || '00:15';

      const exactKey = `exact:${a.apiName}`;
      const exactDraft = state.timeInputDrafts.get(exactKey);
      const exactDraftSeconds = exactTimeSeconds(exactDraft);
      const serverExactSeconds = exactTimeSeconds(r.exactTime || '');
      if (state.timeInputDrafts.has(exactKey) && exactDraftSeconds !== null
        && exactDraftSeconds === serverExactSeconds)
        state.timeInputDrafts.delete(exactKey);
      const ex = tr.querySelector('[data-exact]');
      if (ex) ex.disabled = !known || Boolean(a.isUnlocked);
      if (ex && document.activeElement !== ex && !state.timeInputDrafts.has(exactKey))
        ex.value = r.exactTime || '';
    });
  }

  function applyRowStatus(data) {
    const a = state.achievements.find(x => x.apiName === data.apiName);
    if (!a) return;
    const spoilerChanged = a.isSpoilerRevealed !== data.isSpoilerRevealed;
    a.status = data.status; a.statusKind = data.statusKind;
    a.isUnlocked = data.isUnlocked; a.stateKnown = data.stateKnown; a.isSelected = data.isSelected;
    a.isSpoilerRevealed = data.isSpoilerRevealed;
    updateAchCounters();
    if (spoilerChanged) { renderAchievements(); return; }
    const tr = $('ach-tbody').querySelector(`tr[data-api="${CSS.escape(data.apiName)}"]`);
    if (!tr) return;
    const known = achievementStateKnown(a);
    tr.classList.toggle('is-unlocked', known && Boolean(a.isUnlocked));
    const st = tr.querySelector('[data-cell="status"]');
    if (st) st.innerHTML = statusBadgeHtml(a.statusKind, a.status);
    const chk = tr.querySelector('[data-chk]');
    if (chk) { chk.checked = Boolean(a.isSelected); chk.disabled = !known; }
    tr.querySelectorAll('[data-delay], [data-exact]').forEach(input => { input.disabled = !known || Boolean(a.isUnlocked); });
  }

  function renderChain() {
    const ch = state.chain;
    const dict = currentDict();
    const list = ch.items || [];
    const query = state.schedulerSearch.trim().toLowerCase();
    const visibleItems = list.map((item, index) => ({ item, index })).filter(entry => {
      const item = entry.item;
      return !query || [item.fileName, item.name, item.gameName, item.appId].some(value => String(value || '').toLowerCase().includes(query));
    });
    $('nav-chain-badge').textContent = list.length;
    $('nav-chain-badge').hidden = list.length === 0;
    $('chain-empty').hidden = list.length > 0;
    $('chain-prog-wrap').hidden = !ch.running;
    const runBtn = $('btn-start-chain');
    runBtn.classList.toggle('running', Boolean(ch.running));
    $('btn-start-chain-label').textContent = ch.running ? dict.btnStopChain : dict.btnStartChain;

    $('chain-list').innerHTML = visibleItems.map(entry => {
      const it = entry.item;
      const idx = entry.index;
      const active = ch.running && idx === ch.activeIndex;
      const status = esc(localizeBackendText(it.status || 'pending'));
      const estimate = it.estimatedSeconds ? ` · ≈ ${Math.ceil(it.estimatedSeconds / 60)} ${currentDict().minuteShort}` : '';
      return `<div class="chain-item ${active ? 'active' : ''}">` +
        `<span class="badge ${active ? 'amber' : 'slate'}">${active ? esc(currentDict().statusRunning) : `#${idx + 1}`}</span>` +
        `<div class="chain-item-info"><strong>${esc(it.fileName)}</strong><small>${esc(it.gameName || '')} · AppID: ${it.appId || '—'} · ${it.itemsCount} ${currentDict().taskCount}${estimate} · ${status}</small></div>` +
        `<div class="move-btns"><button class="icon-btn" type="button" data-chain-move="${idx}" data-dir="-1">↑</button>` +
        `<button class="icon-btn" type="button" data-chain-move="${idx}" data-dir="1">↓</button>` +
        `<button class="icon-btn" type="button" data-chain-del="${idx}" title="${esc(currentDict().deleteTitle)}">✕</button></div></div>`;
    }).join('');

    const scheduleList = $('schedule-list');
    if (scheduleList) {
      scheduleList.innerHTML = (ch.schedules || []).filter(s => !query || [s.name, s.id, s.appIds].some(value => String(value || '').toLowerCase().includes(query))).map(s =>
        `<div class="schedule-item"><div><strong>${esc(s.name)}</strong><small>${esc(localizeBackendText(s.mode))} · AppID: ${esc(s.appIds || '—')} · ${s.itemCount} ${currentDict().taskCount} · ≈ ${Math.ceil((s.estimatedSeconds || 0) / 60)} ${currentDict().minuteShort}</small></div>` +
        `<div class="move-btns"><button class="icon-btn" type="button" data-load-schedule="${esc(s.id)}" title="${esc(currentDict().loadTitle)}">▶</button>` +
        `<button class="icon-btn" type="button" data-delete-schedule="${esc(s.id)}" title="${esc(currentDict().deleteTitle)}">✕</button></div></div>`
      ).join('') || `<small class="muted">${esc(currentDict().emptySchedules)}</small>`;
    }

    const history = $('schedule-history');
    if (history) {
      history.innerHTML = (ch.history || []).filter(h => !query || [h.taskName, h.scheduleName, h.details].some(value => String(value || '').toLowerCase().includes(query))).map(h => {
        const cls = h.status === 'error' ? 'red' : h.status === 'skipped' ? 'amber' : 'green';
        return `<div class="history-item"><span class="badge ${cls}">${esc(localizeBackendText(h.status))}</span><div><strong>${esc(h.taskName)}</strong><small>${esc(h.scheduleName)} · ${esc(h.finishedAt)}</small></div></div>`;
      }).join('') || `<small class="muted">${esc(currentDict().emptyHistory)}</small>`;
    }

    $('chain-next-task').textContent = ch.nextTask ? `${dict.schedulerNext}: ${ch.nextTask}` : `${dict.schedulerNext}: —`;
    const rem = ch.remainingSeconds || 0;
    $('chain-estimate').textContent = rem > 0 ? `${dict.schedulerRemaining}: ≈ ${Math.ceil(rem / 60)} ${dict.minuteShort}` : `${dict.schedulerRemaining}: —`;
    $('btn-pause-chain').textContent = ch.paused ? dict.schedulerResume : dict.schedulerPause;

    const simpleScheduler = $('simple-scheduler');
    const simpleGame = $('simple-game');
    if (simpleScheduler) simpleScheduler.hidden = !state.shell.isGameMode;
    if (simpleGame) {
      const appId = Number(state.shell.activeAppId) || 0;
      const game = state.library.find(entry => Number(entry.appId) === appId);
      const name = state.shell.activeGameName || (game && game.name) || `AppID ${appId}`;
      simpleGame.innerHTML = appId ? `<option value="${appId}">${esc(name)}</option>` : `<option value="0">${esc(currentDict().noGameSelected)}</option>`;
      simpleGame.value = String(appId);
      simpleGame.disabled = appId === 0;
    }
  }

  function pushSettingsPatch(patch) {
    send('saveSettings', { settings: patch });
  }

  function tickClock() {
    const d = new Date();
    $('footer-clock').textContent = `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
  }
  tickClock();
  setInterval(tickClock, 15000);

  document.addEventListener('click', e => {
    if (libraryMenu && !e.target.closest('#lib-game-menu,[data-library-menu]')) closeLibraryMenu();
    const nav = e.target.closest('[data-page]');
    if (nav) { setPage(nav.dataset.page); return; }

    const goto = e.target.closest('[data-goto]');
    if (goto) { setPage(goto.dataset.goto); return; }

    const openGame = e.target.closest('[data-open-app]');
    if (openGame) { send('openGame', { appId: Number(openGame.dataset.openApp) }); return; }

    const libChip = e.target.closest('[data-lib-filter]');
    if (libChip) {
      state.libFilter = libChip.dataset.libFilter;
      state.libPage = 0;
      saveLibraryPreferences();
      renderLibrary(); return;
    }

    const libView = e.target.closest('[data-lib-view]');
    if (libView) {
      state.libView = libView.dataset.libView;
      saveLibraryPreferences();
      renderLibrary(); return;
    }
    const libSize = e.target.closest('[data-lib-size]');
    if (libSize) {
      state.libSize = Number(libSize.dataset.libSize);
      saveLibraryPreferences();
      renderLibrary(); return;
    }

    const achChip = e.target.closest('[data-ach-filter]');
    if (achChip) {
      state.achFilter = achChip.dataset.achFilter;
      document.querySelectorAll('[data-ach-filter]').forEach(c => c.classList.toggle('active', c === achChip));
      renderAchievements(); return;
    }

    const eye = e.target.closest('[data-eye]');
    if (eye) { send('toggleSpoiler', { apiName: eye.dataset.eye }); return; }

    const mv = e.target.closest('[data-move]');
    if (mv) { send('moveAchievement', { apiName: mv.dataset.move, dir: Number(mv.dataset.dir) }); return; }

    const preset = e.target.closest('[data-preset]');
    if (preset) { send('applyPreset', { preset: preset.dataset.preset }); return; }

    const cm = e.target.closest('[data-chain-move]');
    if (cm) { send('moveChainItem', { index: Number(cm.dataset.chainMove), dir: Number(cm.dataset.dir) }); return; }

    const cd = e.target.closest('[data-chain-del]');
    if (cd) { send('removeChainItem', { index: Number(cd.dataset.chainDel) }); return; }

    const loadSchedule = e.target.closest('[data-load-schedule]');
    if (loadSchedule) { send('loadSchedule', { id: loadSchedule.dataset.loadSchedule }); return; }

    const deleteSchedule = e.target.closest('[data-delete-schedule]');
    if (deleteSchedule) { send('deleteSchedule', { id: deleteSchedule.dataset.deleteSchedule }); return; }

    const th = e.target.closest('.theme-swatch[data-theme]');
    if (th) { pushSettingsPatch({ bgTheme: th.dataset.theme }); return; }
  });

  $('modal-cancel').onclick = () => closeModal(false);
  $('modal-ok').onclick = () => closeModal(true);
  $('modal-ack').onchange = e => { $('modal-ok').disabled = !e.target.checked; };
  $('btn-sync-lib').onclick = () => send('syncLibrary');
  initializeLibraryPreferences();
  renderLibrary();

  function changeLibraryPage(delta) {
    state.libPage += delta;
    closeLibraryMenu();
    renderLibrary();
    $('main-scroll').scrollTop = 0;
    $('lib-search').focus({ preventScroll: true });
  }
  $('lib-previous').onclick = () => changeLibraryPage(-1);
  $('lib-next').onclick = () => changeLibraryPage(1);
  $('lib-search').oninput = e => {
    state.libSearch = e.target.value;
    state.libPage = 0;
    clearTimeout(librarySearchTimer);
    librarySearchTimer = setTimeout(renderLibrary, 100);
  };
  $('lib-sort').onchange = e => {
    state.libSort = e.target.value;
    state.libPage = 0;
    saveLibraryPreferences();
    renderLibrary();
  };
  $('lib-select-mode').onclick = () => {
    state.libSelecting = !state.libSelecting;
    if (!state.libSelecting && state.library.some(game => game.isBulkSelected)) send('clearLibrarySelection');
    renderLibrary();
  };
  const libGrid = $('lib-grid');
  libGrid.addEventListener('change', e => {
    if (!state.libSelecting || !e.target.matches('[data-game-check]')) return;
    const game = libraryIndex.get(Number(e.target.dataset.gameCheck));
    if (game?.isOwned) send('selectLibraryGame', { appId: game.appId, selected: e.target.checked });
  });
  libGrid.addEventListener('click', e => {
    const menuButton = e.target.closest('[data-library-menu]');
    if (menuButton) {
      if (libraryMenu?.anchor === menuButton) closeLibraryMenu(true);
      else openLibraryMenu(menuButton.closest('.game-card-shell'));
      return;
    }
    const button = e.target.closest('[data-library-open]');
    if (!button) return;
    const game = libraryIndex.get(Number(button.dataset.libraryOpen));
    if (!game) return;
    if (state.libSelecting) {
      const checkbox = button.parentElement.querySelector('[data-game-check]');
      if (!checkbox.disabled) checkbox.click();
    } else send('openGame', { appId: game.appId });
  });
  libGrid.addEventListener('contextmenu', e => {
    const card = e.target.closest('.game-card-shell');
    if (!card) return;
    e.preventDefault();
    openLibraryMenu(card, e.clientX || e.clientY ? { x: e.clientX, y: e.clientY } : null);
  });
  const libraryMenuElement = $('lib-game-menu');
  document.body.append(libraryMenuElement);
  $('lib-menu-open').onclick = () => useLibraryMenu('open');
  $('lib-menu-favorite').onclick = () => useLibraryMenu('favorite');
  $('lib-menu-select').onclick = () => useLibraryMenu('select');
  libraryMenuElement.addEventListener('keydown', e => {
    if (e.key === 'Escape' || e.key === 'Tab') {
      e.preventDefault();
      closeLibraryMenu(true);
      return;
    }
    if (!['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(e.key)) return;
    e.preventDefault();
    const buttons = Array.from(libraryMenuElement.querySelectorAll('button:not(:disabled)'));
    const index = buttons.indexOf(document.activeElement);
    const next = e.key === 'Home' ? 0 : e.key === 'End' ? buttons.length - 1
      : (index + (e.key === 'ArrowDown' ? 1 : -1) + buttons.length) % buttons.length;
    buttons[next]?.focus({ preventScroll: true });
  });
  $('main-scroll').addEventListener('scroll', () => closeLibraryMenu(), { passive: true });
  window.addEventListener('resize', () => closeLibraryMenu());
  $('btn-select-all-games').onclick = () => send('selectAllLibraryGames');
  $('btn-clear-game-selection').onclick = () => send('clearLibrarySelection');
  $('btn-bulk-unlock').onclick = async () => {
    const account = libraryFavoriteAccount;
    const count = state.library.filter(g => g.isBulkSelected).length;
    if (!count) { toast('warn', currentDict().bulkNoGames); return; }
    if (await confirmModal(d => [d.bulkConfirmUnlockTitle, d.bulkConfirmCount.replace('{count}', count) + '\n\n' + d.bulkDisclaimer], true, true)
      && account && account === libraryFavoriteAccount)
      send('startBulkQueue', { operation: 'unlock', confirmed: true });
  };
  $('btn-bulk-reset').onclick = async () => {
    const account = libraryFavoriteAccount;
    const count = state.library.filter(g => g.isBulkSelected).length;
    if (!count) { toast('warn', currentDict().bulkNoGames); return; }
    if (await confirmModal(d => [d.bulkConfirmResetTitle, d.bulkConfirmCount.replace('{count}', count) + '\n\n' + d.bulkWarning + '\n\n' + d.bulkDisclaimer], true, true)
      && account && account === libraryFavoriteAccount)
      send('startBulkQueue', { operation: 'reset', confirmed: true });
  };
  $('btn-bulk-pause').onclick = () => send('pauseBulkQueue');
  $('btn-bulk-resume').onclick = () => send('resumeBulkQueue');
  $('btn-bulk-report').onclick = () => send('saveBulkReport');

  $('btn-back-library').onclick = () => send('closeGameWindow');
  $('ach-search').oninput = e => { state.achSearch = e.target.value; renderAchievements(); };
  $('scheduler-search').oninput = e => { state.schedulerSearch = e.target.value; renderChain(); };

  $('ach-chk-all').onchange = e => {
    const ids = Array.from($('ach-tbody').querySelectorAll('tr')).map(r => r.dataset.api);
    if (e.target.checked) send('selectAllLocked', { apiNames: ids });
    else send('unselectAll');
  };
  $('btn-sel-locked').onclick = () => send('selectAllLocked');
  $('btn-unsel-all').onclick = () => send('unselectAll');
  $('btn-sort-rarity').onclick = () => send('sortAchievements', { mode: 'rarity' });
  $('btn-sort-schema').onclick = () => send('sortAchievements', { mode: 'schema' });
  $('btn-save-json').onclick = () => send('saveJson');
  $('btn-load-json').onclick = () => send('loadJson');
  let asfBusy = false;
  let asfSwitchPending = false;
  let asfRequestId = '';
  let asfRequestNumber = 0;
  let asfResponseTimer;
  let asfStatusText = '';
  let asfPendingCommand = '';
  let asfQueuedBotCreation = null;
  let credentialTimeout;
  function clearAsfSecrets() {
    clearTimeout(credentialTimeout);
    asfQueuedBotCreation = null;
    $('asf-steam-password').value = '';
    $('asf-input-value').value = '';
    $('asf-password').value = '';
    $('asf-same-account').checked = false;
  }
  function expireCredentials() {
    clearTimeout(credentialTimeout);
    credentialTimeout = setTimeout(() => {
      clearAsfSecrets();
      updateAsfButtons();
    }, 120000);
  }
  for (const id of ['asf-steam-password', 'asf-input-value', 'asf-password'])
    $(id).addEventListener('input', expireCredentials);
  let asfLiveSnapshot = null;
  function showAsfStatus(text, tone = 'normal') {
    asfStatusText = /InvalidPassword/.test(text || '')
      ? text + (document.documentElement.lang === 'en'
        ? '\nCheck your Steam account name and password in ASF settings.'
        : '\nПроверьте имя для входа в Steam и пароль в настройках ASF. Используйте логин, а не ник профиля.')
      : text;
    $('asf-status').dataset.tone = tone;
    renderAsfStatus();
    renderFarmToolbar();
  }
  function renderAsfStatus() {
    $('asf-status').textContent = asfStatusText.split('\n').map(localizeBackendText).join('\n');
  }
  function renderAsfLiveStatus() {
    const status = $('asf-launch-status');
    const d = asfLiveSnapshot;
    if (!d) { status.hidden = true; status.textContent = ''; return; }
    const prompt = d.snapshot;
    const progress = d.launchProgress;
    const trustworthy = !['offline', 'lost', 'checking', 'error'].includes(steamActivity?.view.Kind);
    const activityKind = steamActivity?.view.Account === d.key ? steamActivity.view.Kind : '';
    const english = document.documentElement.lang === 'en';
    const farm = activityKind === 'toAsf' ? (english ? 'Switching to ASF…' : 'Переключение на ASF…')
      : activityKind === 'preparing' ? (english ? 'Checking farm queue' : 'Проверка очереди фарма') : prompt.Farm;
    let launchLine = d.launch || d.process;
    let initialSetupHelp = '';
    if (progress?.IsPending) {
      const dict = currentDict();
      const stage = dict['asfStage' + progress.Stage] || dict.asfStageProcess;
      const elapsedSeconds = Math.max(0, Math.floor((Date.now() - progress.StartedAt) / 1000));
      const elapsed = `${String(Math.floor(elapsedSeconds / 60)).padStart(2, '0')}:${String(elapsedSeconds % 60).padStart(2, '0')}`;
      launchLine = `${stage} — ${elapsed}`;
      if (progress.IsFirstRun && elapsedSeconds >= 60) initialSetupHelp = dict.asfInitialSetupHelp;
    }
    const show = [launchLine, initialSetupHelp, prompt.Ipc ? 'IPC: ' + prompt.Ipc : '',
      trustworthy && prompt.Steam ? 'Steam: ' + prompt.Steam : '',
      trustworthy && farm && prompt.Steam === 'Connected' ? 'Farm: ' + farm : ''];
    const live = show.filter(Boolean).join('\n').split('\n').map(localizeBackendText).join('\n');
    if (status.textContent !== live) status.textContent = live;
    status.hidden = !live;
  }
  let asfAccount = '';
  let asfBoundBot = '';
  let asfBotDraft = null;
  let asfCanControl = false;
  let asfRevision = 0;
  let asfDirty = false;
  let asfPrompt = null;
  let farmFilter = 'all';
  let farmDashboardSnapshot = null;
  let farmObservedAt = null;

  function farmDuration(seconds) {
    const whole = Math.max(0, Math.floor(seconds));
    return [Math.floor(whole / 3600), Math.floor(whole / 60) % 60, whole % 60]
      .map(value => String(value).padStart(2, '0')).join(':');
  }

  function renderFarmClock() {
    $('farm-elapsed').textContent = farmObservedAt === null ||
      Date.now() - farmDashboardSnapshot.received > 12000
      ? '—' : farmDuration((Date.now() - farmObservedAt) / 1000);
  }

  function renderFarmDashboard() {
    const dict = currentDict();
    const data = farmDashboardSnapshot;
    const fresh = data && data.key === (state.shell.steamId || '') && Date.now() - data.received <= 12000;
    const prompt = fresh ? data.snapshot : null;
    const farming = prompt?.Steam === 'Connected' && prompt.Farm === 'Farming';
    const active = new Map((farming ? prompt.CurrentGamesFarming || [] : [])
      .filter(game => game?.AppID > 0).map(game => [game.AppID, game]));
    const queue = new Map(active);
    for (const game of prompt?.GamesToFarm || []) {
      if (game?.AppID > 0 && !queue.has(game.AppID)) queue.set(game.AppID, game);
    }
    const queueKnown = Array.isArray(prompt?.GamesToFarm) && prompt.GamesToFarm.every(game => game?.AppID > 0);
    const countKnown = queueKnown && (!farming || (Array.isArray(prompt.CurrentGamesFarming) &&
      prompt.CurrentGamesFarming.every(game => game?.AppID > 0))) &&
      [...queue.values()].every(game => Number.isInteger(game.CardsRemaining));
    const number = value => value.toLocaleString(document.documentElement.lang);
    $('farm-cards-left').textContent = countKnown ? number([...queue.values()]
      .reduce((total, game) => total + game.CardsRemaining, 0)) : '—';
    $('farm-game-count').textContent = queueKnown ? dict.farmGamesCount.replace('{0}', number(queue.size)) : '';
    $('farm-active-count').textContent = prompt?.Steam === 'Connected' &&
      Array.isArray(prompt.CurrentGamesFarming) && prompt.CurrentGamesFarming.every(game => game?.AppID > 0)
      ? number(active.size) : '—';
    const minutes = queueKnown && Number.isFinite(prompt.EstimatedFarmSeconds)
      ? Math.ceil(prompt.EstimatedFarmSeconds / 60) : null;
    $('farm-estimate').textContent = minutes === null ? '—' : minutes < 60
      ? dict.farmEstimateShort.replace('{0}', number(minutes))
      : dict.farmEstimateHours.replace('{0}', number(Math.floor(minutes / 60))).replace('{1}', number(minutes % 60));
    renderFarmClock();

    function renderGames(id, games, empty) {
      const list = $(id);
      const signature = JSON.stringify([document.documentElement.lang, empty,
        games.map(game => [game.AppID, game.GameName, game.CardsRemaining, game.HoursPlayed, active.has(game.AppID)])]);
      if (list.dataset.rendered === signature) return;
      list.dataset.rendered = signature;
      if (!games.length) {
        const message = document.createElement('p');
        message.className = 'farm-empty';
        message.textContent = empty;
        list.replaceChildren(message);
        return;
      }
      list.replaceChildren(...games.map(game => {
        const row = document.createElement('article');
        row.className = 'farm-game';
        const art = document.createElement('div');
        art.className = 'farm-game-art';
        const cover = document.createElement('img');
        cover.alt = '';
        cover.loading = 'lazy';
        cover.src = coverUrl(game.AppID);
        cover.onerror = () => cover.remove();
        art.append(cover);
        const copy = document.createElement('div');
        const name = document.createElement('strong');
        name.textContent = game.GameName || 'AppID ' + game.AppID;
        const stats = document.createElement('small');
        const cards = Number.isInteger(game.CardsRemaining)
          ? dict.farmCardsCount.replace('{0}', number(game.CardsRemaining)) : '';
        const hours = Number.isFinite(game.HoursPlayed)
          ? dict.farmHoursShort.replace('{0}', number(Math.round(game.HoursPlayed * 10) / 10)) : '';
        stats.textContent = [cards, hours].filter(Boolean).join(' · ');
        if (hours) stats.title = dict.farmPlaytime.replace('{0}', number(Math.round(game.HoursPlayed * 10) / 10));
        copy.append(name, stats);
        const phase = document.createElement('span');
        phase.className = 'farm-game-phase';
        phase.dataset.farming = String(active.has(game.AppID));
        phase.textContent = active.has(game.AppID) ? dict.farmInProgress : dict.farmWaiting;
        row.append(art, copy, phase);
        return row;
      }));
    }

    const shown = [...queue.values()].filter(game => farmFilter === 'all' ||
      active.has(game.AppID) === (farmFilter === 'active'));
    $('farm-queue-count').textContent = queueKnown ? dict.farmGamesCount.replace('{0}', number(shown.length)) : '';
    renderGames('farm-queue', shown, queueKnown ? dict.farmNoGames : dict.farmUnavailable);
  }

  $('farm-filters').onclick = event => {
    const selected = event.target.closest('button[data-farm-filter]');
    if (!selected) return;
    farmFilter = selected.dataset.farmFilter;
    $('farm-filters').querySelectorAll('button').forEach(button =>
      button.setAttribute('aria-pressed', String(button === selected)));
    renderFarmDashboard();
  };
  function applyAsfAccount(key, bot, enabled) {
    const changedAccount = asfAccount !== key;
    const changedBinding = asfBoundBot !== bot;
    if (changedAccount || changedBinding) {
      clearAsfSecrets();
      asfPrompt = null;
      $('asf-edit-credentials').setAttribute('aria-expanded', 'false');
    }
    if (changedAccount) {
      asfQueuedBotCreation = null;
      asfBotDraft = null;
      asfLiveSnapshot = null;
      renderAsfLiveStatus();
      showAsfStatus('');
      $('asf-steam-login').value = '';
      $('asf-steam-password').value = '';
      $('asf-input-value').value = '';
      $('asf-same-account').checked = false;
    }
    asfAccount = key;
    asfBoundBot = bot;
    asfCanControl = Boolean(key && enabled && bot);
    renderAsfCredentialForm();
    $('asf-bot').readOnly = Boolean(bot);
    if (bot) asfBotDraft = null;
    const displayedBot = bot || asfBotDraft || '';
    if ($('asf-bot').value !== displayedBot) $('asf-bot').value = displayedBot;
    renderAsfAccount();
  }
  function renderAsfCredentialForm() {
    const edit = $('asf-edit-credentials');
    const bound = Boolean(asfBoundBot);
    edit.hidden = !bound;
    $('asf-create-fields').hidden = bound && edit.getAttribute('aria-expanded') !== 'true';
    const save = $('asf-create-bot');
    const label = bound ? 'asfUpdateButton' : 'asfCreateButton';
    save.dataset.i18n = label;
    save.textContent = currentDict()[label];
  }
  $('asf-edit-credentials').onclick = () => {
    if (asfBusy || !asfBoundBot) return;
    const edit = $('asf-edit-credentials');
    const open = edit.getAttribute('aria-expanded') !== 'true';
    edit.setAttribute('aria-expanded', String(open));
    if (!open) {
      clearAsfSecrets();
      updateAsfButtons();
      $('asf-same-account').checked = false;
    }
    renderAsfCredentialForm();
    if (open) $('asf-steam-login').focus();
  };
  function renderAsfAccount() {
    const bot = asfBoundBot;
    const key = asfAccount;
    const english = document.documentElement.lang === 'en';
    $('asf-bot-state').textContent = bot ? (english ? 'Bound' : 'Привязан')
      : (english ? 'Setup required' : 'Нужна настройка');
    const profile = key && key === state.shell.steamId ? state.shell : null;
    const name = profile?.persona && profile.persona !== "Steam" ? profile.persona : key;
    $("asf-account").textContent = name || (english ? "Open Steam and sign in" : "Откройте Steam и войдите в аккаунт");
    $("asf-account").title = key;
    const avatar = $("asf-account-avatar");
    if (profile?.personaAvatar) avatar.src = profile.personaAvatar;
    else avatar.removeAttribute("src");
    avatar.hidden = !profile?.personaAvatar;
    $("asf-account-initial").hidden = !avatar.hidden;
  }

  let gameTimeView = { games: [], sessions: [], account: '', steamConnected: false, busy: false, activeCount: 0,
    completedCount: 0, categoryStartedUtc: null, selectedGames: new Set(), perGame: {}, sort: 'name', mode: 'time', duration: '3600' };
  const gameTimeBatches = new Map();
  const gameTimeRetrySettings = new Map();
  let gameTimeLastBatch = [];
  let gameTimeRequestSequence = 0;
  const gameTimeStatusLabels = {
    Pending: ['В очереди', 'Queued'], Preparing: ['Подготовка', 'Preparing'],
    Starting: ['Запускается…', 'Starting…'], Running: ['Активна', 'Running'],
    Stopping: ['Останавливается…', 'Stopping…'], Completed: ['Завершена', 'Completed'],
    Cancelled: ['Остановлена', 'Stopped'], Failed: ['Ошибка', 'Failed'],
    TimedOut: ['Превышено время ожидания', 'Timed out']
  };
  const gameTimeReasonLabels = {
    DurationReached: ['Достигнута длительность', 'Duration reached'],
    EstimatedTargetReached: ['Исчерпано расчётное время до цели Steam', 'Estimated time to Steam goal elapsed'],
    UserStopped: ['Остановлено пользователем', 'Stopped by user'],
    CoordinatorStopped: ['Остановлено при переключении Steam', 'Stopped by Steam switch'],
    SteamDisconnected: ['Steam отключён', 'Steam disconnected'],
    AccountChanged: ['Изменён аккаунт Steam', 'Steam account changed'],
    WorkerFailed: ['Сбой процесса игрового времени', 'Playtime worker failed'],
    Closing: ['Закрытие SAM', 'SAM closing'],
    SwitchDeclined: ['Переключение отменено', 'Steam switch declined'],
    PreparationFailed: ['Не удалось подготовить сессию Steam', 'Steam session preparation failed']
  };
  function gameTimeLabel(labels, key) {
    return labels[key]?.[document.documentElement.lang === 'en' ? 1 : 0] || '';
  }
  let gameTimeResults = new Map();
  let gameTimeLastSettings = new Map();
  let gameTimePresets = [];
  let gameTimeStopAllPending = false;
  const gameTimeSelectedSessions = new Set();

  function renderGameTimeResults() {
    const host = $('gametime-results');
    const active = new Set(gameTimeView.sessions.map(session => Number(session.appId)));
    const results = new Map((gameTimeView.recent || []).slice().reverse().map(item => [Number(item.AppId), item]));
    for (const item of gameTimeLastBatch)
      if (item.Status !== 'Running') results.set(Number(item.AppId), item);
    gameTimeResults = new Map([...results].filter(([id]) => !active.has(id)));
    const dict = currentDict();
    const retryErrors = [...gameTimeResults].some(([id, item]) =>
      ['Failed', 'TimedOut'].includes(item.Status) && gameTimeCanRetry(id));
    host.hidden = gameTimeResults.size === 0;
    host.innerHTML = host.hidden ? '' : '<div class="gametime-result-actions"><h3>' +
      (document.documentElement.lang === 'en' ? 'Session results' : 'Результаты сессий') +
      '</h3>' + (retryErrors ? '<button class="btn-outline" type="button" data-gametime-retry-errors>' +
        esc(dict.gameTimeRetryErrors) + '</button>' : '') + '</div><ul>' + Array.from(gameTimeResults, ([id, item]) => {
        const name = item.Name || ('AppID ' + id);
        const status = gameTimeLabel(gameTimeStatusLabels, item.Status);
        const detail = item.Detail || gameTimeLabel(gameTimeReasonLabels, item.Reason);
        const retryable = ['Completed', 'Failed', 'TimedOut'].includes(item.Status) && gameTimeCanRetry(id);
        return '<li><strong>' + esc(name) + '</strong> · ' + esc(status) +
          (detail ? ' · ' + esc(detail) : '') + (retryable ? '<button class="btn-outline" type="button" data-gametime-retry="' + id + '">' +
            esc(dict.gameTimeRetry) + '</button>' : '') + '</li>';
      }).join('') + '</ul>';
    updateGameTimeRetryButtons();
  }

  function gameTimeCanRetry(id) {
    return gameTimeGamesById.has(id) && (gameTimeLastSettings.has(id) || gameTimeRetrySettings.has(id));
  }

  function updateGameTimeRetryButtons() {
    const disabled = !gameTimeView.steamConnected || gameTimeView.busy || gameTimeBatches.size > 0;
    for (const button of $('gametime-results').querySelectorAll('button')) button.disabled = disabled;
  }

  function storedGameTimeOption(game) {
    if (game.Mode === 'target') return { mode: 'target', target: String(game.TargetHours) };
    if (game.Mode === 'unlimited') return { mode: '0' };
    if (game.Mode === 'duration') return { mode: 'custom', minutes: Number(game.DurationSeconds) / 60 };
    return null;
  }

  function applyGameTimePreferences(data) {
    if (data.account !== gameTimeView.account) return;
    gameTimeLastSettings = new Map((data.saved.Last || []).filter(Boolean)
      .map(game => [Number(game.AppId), storedGameTimeOption(game)]).filter(([, option]) => option));
    gameTimePresets = (data.saved.Presets || []).filter(set => set?.Name && Array.isArray(set.Games));
    renderGameTimePresets();
    renderGameTimeResults();
  }

  function renderGameTimePresets() {
    const select = $('gametime-preset-select');
    const previous = select.selectedOptions[0]?.textContent;
    select.replaceChildren(new Option(currentDict().gameTimeNoPreset, ''));
    gameTimePresets.forEach((preset, index) => {
      const option = new Option(preset.Name, String(index));
      select.add(option);
      if (preset.Name === previous) select.value = String(index);
    });
  }

  function renderGameTimeBatchResult(result) {
    const command = gameTimeBatches.get(result.RequestId);
    if (!command || command.account !== result.Account) return;
    gameTimeBatches.delete(result.RequestId);
    if (gameTimeView.account !== result.Account) return;
    gameTimeLastBatch = result.Games || [];
    for (const item of gameTimeLastBatch) {
      const id = Number(item.AppId);
      const game = command.games.find(entry => entry.appId === id);
      if (game && ['Failed', 'TimedOut', 'Cancelled'].includes(item.Status)) {
        gameTimeRetrySettings.set(id, game.mode === 'target' ? { mode: 'target', target: String(game.targetHours) }
          : game.mode === 'unlimited' ? { mode: '0' }
          : { mode: 'custom', minutes: game.durationSeconds / 60 });
      }
    }
    renderGameTimeStartButton();
    renderGameTimeResults();
  }

  const gameTimeGamesById = new Map();
  const gameTimeSortedGames = new Map();
  let gameTimeCategoryAnchor = 0;
  let gameTimeLastSync = 0;

  function acceptGameTimeAccount(account) {
    if (account !== gameTimeView.account) {
      gameTimeView = { ...gameTimeView, account, games: [], sessions: [], selectedGames: new Set(),
        perGame: {}, recent: [], categoryElapsedMs: 0, categoryRunning: false };
      gameTimeGamesById.clear();
      gameTimeSortedGames.clear();
      gameTimeRetrySettings.clear();
      gameTimeBatches.clear();
      gameTimeStopsPending.clear();
      gameTimeLastBatch = [];
      gameTimeResults.clear();
      gameTimeLastSettings.clear();
      gameTimePresets = [];
      gameTimeSelectedSessions.clear();
      gameTimeStopAllPending = false;
      gameTimeView.finishedElapsedMs = 0;
      $('gametime-preset-name').value = '';
      $('gametime-target-hours').value = '';
      $('gametime-custom-minutes').value = '60';
      $('gametime-mode-time').click();
      $('gametime-duration-options').querySelector('[data-game-time-duration="3600"]').click();
      renderGameTimePresets();
      if ($('gametime-edit-dialog').open) $('gametime-edit-dialog').close();
      $('steam-recovery').hidden = true;
      $('gametime-batch-progress').hidden = true;
    }
    return true;
  }

  function applySteamRecovery(data) {
    if (data.account !== gameTimeView.account && data.account !== String(state.shell.steamId || 0)) return;
    const kinds = data.processes || [];
    $('steam-recovery').hidden = kinds.length === 0 && !data.needsAsfReview;
    const en = document.documentElement.lang === 'en';
    const labels = en ? { GameTime: 'Playtime', Scheduler: 'Scheduler', Achievements: 'Achievements' }
      : { GameTime: 'Игровое время', Scheduler: 'Планировщик', Achievements: 'Достижения' };
    const messages = [];
    if (kinds.length) messages.push((en ? 'Verified SAM processes: ' : 'Проверенные процессы SAM: ') +
      kinds.length + ' · ' + [...new Set(kinds.map(kind => labels[kind] || kind))].join(', '));
    if (data.needsAsfReview) messages.push(en ? 'An ASF switch was interrupted. Check ASF diagnostics.'
      : 'Предыдущее переключение ASF прервано. Проверьте диагностику ASF.');
    $('steam-recovery-status').textContent = messages.join(' ');
    $('steam-recovery-stop').hidden = kinds.length === 0;
    $('steam-recovery-stop').dataset.account = data.account;
  }
  $('steam-recovery-stop').addEventListener('click', event =>
    send('steamRecoveryStop', { account: event.currentTarget.dataset.account }));

  function gameTimeElapsed(session) {
    return ((session.elapsedMs || 0) + (session.status === 'Running'
      ? Math.max(0, performance.now() - session.observedAt) : 0)) / 1000;
  }

  function applyGameTimeSessions(data, update) {
    if (!acceptGameTimeAccount(data.account)) return;
    const previousIds = new Set(gameTimeView.sessions.map(session => Number(session.appId)));
    const observedAt = performance.now();
    const stamp = session => ({ ...session, observedAt });
    if (update) {
      const index = gameTimeView.sessions.findIndex(item => item.appId === data.appId);
      if (data.session && index >= 0) gameTimeView.sessions[index] = stamp(data.session);
      else if (data.session) gameTimeView.sessions.push(stamp(data.session));
      else if (index >= 0) gameTimeView.sessions.splice(index, 1);
    } else gameTimeView.sessions = (data.sessions || []).map(stamp);
    const ids = new Set(gameTimeView.sessions.map(session => Number(session.appId)));
    $('gametime-active-count').textContent = String(gameTimeView.sessions.filter(item => item.status === 'Running').length);
    for (const id of gameTimeStopsPending) if (!ids.has(id)) gameTimeStopsPending.delete(id);
    for (const id of gameTimeSelectedSessions) if (!ids.has(id)) gameTimeSelectedSessions.delete(id);
    renderGameTimeClock();
    if (!$('gametime-add-modal').hidden && (ids.size !== previousIds.size || [...ids].some(id => !previousIds.has(id))))
      renderGameTimePicker();
    if (ids.size !== previousIds.size || [...ids].some(id => !previousIds.has(id))) renderGameTimeResults();
  }

  function applyGameTimeLibrary(data) {
    if (!acceptGameTimeAccount(data.account)) return;
    gameTimeView.games = data.games || [];
    gameTimeGamesById.clear();
    gameTimeSortedGames.clear();
    for (const game of gameTimeView.games) gameTimeGamesById.set(Number(game.appId), game);
    if (!$('gametime-add-modal').hidden) renderGameTimePicker();
    renderGameTimeClock();
  }

  function applyGameTimeSummary(data) {
    if (!acceptGameTimeAccount(data.account)) return;
    gameTimeView = { ...gameTimeView, ...data.summary, categoryElapsedMs: data.categoryElapsedMs,
      recent: data.recent || [] };
    gameTimeCategoryAnchor = performance.now();
    $('gametime-account-status').textContent = gameTimeView.steamConnected ? currentDict().gameTimeSteamOnline : currentDict().gameTimeSteamOffline;
    $('gametime-account-status').dataset.connected = String(Boolean(gameTimeView.steamConnected));
    renderGameTimeStartButton();
    renderGameTimeClock();
    renderGameTimeResults();
  }

  function applyGameTimeBatchProgress(data) {
    if (data.account !== gameTimeView.account || !gameTimeBatches.has(data.requestId)) return;
    const progress = $('gametime-batch-progress');
    progress.hidden = false;
    const language = document.documentElement.lang;
    const format = new Intl.NumberFormat(language);
    progress.textContent = (language === 'en' ? 'Launch results · ' : 'Результаты запуска · ') +
      format.format(data.resolved) + ' / ' + format.format(data.total);
  }

  function gameTimeClock(totalSeconds) {
    const seconds = Math.max(0, Math.floor(totalSeconds || 0));
    const hours = Math.floor(seconds / 3600);
    return String(hours).padStart(2, '0') + ':' + String(Math.floor(seconds / 60) % 60).padStart(2, '0') + ':' + String(seconds % 60).padStart(2, '0');
  }
  function gameTimeHours(minutes) {
    return minutes == null ? currentDict().gameTimeSteamUnavailable
      : (Number(minutes) / 60).toLocaleString(document.documentElement.lang, { maximumFractionDigits: 1 }) + ' ' + currentDict().gameHours;
  }
  function renderGameTimePicker() {
    const dict = currentDict();
    const query = $('gametime-search').value.trim().toLowerCase();
    const language = document.documentElement.lang;
    const key = gameTimeView.sort + ':' + language;
    let sorted = gameTimeSortedGames.get(key);
    if (!sorted) {
      const collator = new Intl.Collator(language);
      sorted = gameTimeView.games.map(game => ({ game, search: (game.name || '').toLocaleLowerCase(language), id: String(game.appId) }));
      sorted.sort((a, b) => (gameTimeView.sort === 'playtime'
        ? Number(b.game.playtimeMinutes ?? b.game.lastLibraryMinutes ?? -1) - Number(a.game.playtimeMinutes ?? a.game.lastLibraryMinutes ?? -1)
        : 0) || collator.compare(a.search, b.search));
      gameTimeSortedGames.set(key, sorted);
    }
    const games = query ? sorted.filter(item => item.search.includes(query) || item.id.includes(query)) : sorted;
    const active = new Set((gameTimeView.sessions || []).map(session => Number(session.appId)));
    $('gametime-no-games').hidden = games.length !== 0;
    $('gametime-picker-hint').hidden = Boolean(query) || games.length <= 150;
    $('gametime-picker').innerHTML = games.slice(0, 150).map(({ game }) => {
      const id = Number(game.appId);
      const isActive = active.has(id);
      const selected = gameTimeView.selectedGames.has(id);
      const total = game.playtimeMinutes == null
        ? (game.lastLibraryMinutes == null ? dict.gameTimeNoPlaytime
          : gameTimeHours(game.lastLibraryMinutes) + ' · ' + dict.gameTimeCached)
        : gameTimeHours(game.playtimeMinutes);
      return `<label class="gametime-game${selected ? ' selected' : ''}${isActive ? ' is-active' : ''}">
        <input type="checkbox" data-game-time-select="${id}" ${selected ? 'checked' : ''} ${isActive ? 'disabled' : ''} />
        <img loading="lazy" decoding="async" src="${esc(coverUrl(id))}" alt="" onerror="this.hidden=true" />
        <span><strong>${esc(game.name || ('AppID ' + game.appId))}</strong><small>${esc(total)}</small></span>
        ${isActive ? `<small class="gametime-active-label">${esc(dict.gameTimeAlreadyActive)}</small>` : '<span aria-hidden="true"></span>'}
      </label>`;
    }).join('');
    $('gametime-selected-count').textContent = String(gameTimeView.selectedGames.size);
    renderGameTimeSelectedConfigs();
    renderGameTimeStartButton();
  }
  function renderGameTimeSelectedConfigs() {
    const host = $('gametime-selected-configs');
    const dict = currentDict();
    const selected = gameTimeView.games.filter(game => gameTimeView.selectedGames.has(Number(game.appId)));
    host.hidden = selected.length === 0;
    host.innerHTML = selected.map(game => {
      const id = Number(game.appId), option = gameTimeView.perGame[id] || { mode: 'common', minutes: 60, target: '' };
      const custom = option.mode === 'custom', target = option.mode === 'target';
      return `<details class="gametime-selected-config"><summary>${esc(game.name || ('AppID ' + id))} <span>${esc(dict.gameTimeIndividual)}</span></summary>
        <div class="gametime-individual-fields">
          <label><span>${esc(dict.gameTimePerGame)}</span><select data-game-time-option="${id}">
            <option value="common" ${option.mode === 'common' ? 'selected' : ''}>${esc(dict.gameTimeUseCommon)}</option>
            <option value="3600" ${option.mode === '3600' ? 'selected' : ''}>${esc(dict.gameTimeShort1Hour)}</option><option value="10800" ${option.mode === '10800' ? 'selected' : ''}>${esc(dict.gameTimeShort3Hours)}</option>
            <option value="28800" ${option.mode === '28800' ? 'selected' : ''}>${esc(dict.gameTimeShort8Hours)}</option><option value="custom" ${custom ? 'selected' : ''}>${esc(dict.gameTimeCustom)}</option>
            <option value="43200" ${option.mode === '43200' ? 'selected' : ''}>${esc(dict.gameTimeShort12Hours)}</option>
            <option value="86400" ${option.mode === '86400' ? 'selected' : ''}>${esc(dict.gameTimeShort24Hours)}</option>
            <option value="0" ${option.mode === '0' ? 'selected' : ''}>${esc(dict.gameTimeUnlimited)}</option><option value="target" ${target ? 'selected' : ''}>${esc(dict.gameTimeTargetMode)}</option>
          </select></label>
          <label data-game-time-custom-wrap="${id}" ${custom ? '' : 'hidden'}><span>${esc(dict.gameTimeCustomMinutes)}</span><input data-game-time-custom="${id}" class="text-input" type="number" min="1" max="43200" value="${esc(option.minutes ?? '')}" /></label>
          <label data-game-time-target-wrap="${id}" ${target ? '' : 'hidden'}><span>${esc(dict.gameTimeTarget)}</span><input data-game-time-target="${id}" class="text-input" type="number" min="0.1" max="100000" step="0.1" value="${esc(option.target || '')}" placeholder="${esc(dict.gameTimeTargetPlaceholder)}" /></label>
        </div></details>`;
    }).join('');
  }
  function renderGameTimeStartButton() {
    const dict = currentDict();
    const start = $('gametime-start');
    const busy = gameTimeView.busy || gameTimeBatches.size > 0;
    const ready = gameTimeView.steamConnected && gameTimeView.selectedGames.size > 0 && !busy;
    start.disabled = !ready;
    start.textContent = busy ? dict.gameTimeBusy : dict.gameTimeStartSelected;
    updateGameTimeRetryButtons();
  }
  const gameTimeStopsPending = new Set();
  function gameTimeConfirmedDuration(minutes) {
    if (minutes == null) return currentDict().gameTimeSteamUnavailable;
    const language = document.documentElement.lang;
    const format = new Intl.NumberFormat(language);
    const total = Math.round(minutes);
    const en = language === 'en';
    const hours = Math.floor(total / 60);
    const rest = total % 60;
    return (hours ? format.format(hours) + (en ? ' h' : ' ч') : '') +
      (rest || !hours ? (hours ? ' ' : '') + format.format(rest) + (en ? ' min' : ' мин') : '');
  }
  function renderGameTimeClock() {
    const dict = currentDict();
    const sessions = gameTimeView.sessions;
    const host = $('gametime-sessions');
    const badge = $('gametime-active-badge');
    const running = sessions.filter(session => session.status === 'Running').length;
    const queued = sessions.filter(session => ['Pending', 'Preparing', 'Starting'].includes(session.status)).length;
    const canStop = session => session.status !== 'Stopping' && !gameTimeView.stoppingAll &&
      !gameTimeStopsPending.has(Number(session.appId));
    badge.hidden = sessions.length === 0;
    badge.textContent = String(sessions.length);
    $('gametime-active-count').textContent = String(running);
    $('gametime-queued-count').textContent = String(queued);
    $('gametime-completed-count').textContent = String(gameTimeView.completedCount || 0);
    $('gametime-stop-all').disabled = gameTimeStopAllPending || !sessions.some(canStop);
    $('gametime-stop-selected').disabled = gameTimeStopAllPending ||
      !sessions.some(session => gameTimeSelectedSessions.has(Number(session.appId)) && canStop(session));
    $('gametime-add').disabled = !gameTimeView.steamConnected;
    const categoryElapsed = ((gameTimeView.categoryElapsedMs || 0) + (gameTimeView.categoryRunning
      ? Math.max(0, performance.now() - gameTimeCategoryAnchor) : 0)) / 1000;
    $('gametime-overall-elapsed').textContent = gameTimeClock(categoryElapsed);
    const total = sessions.reduce((sum, session) => sum + gameTimeElapsed(session), (gameTimeView.finishedElapsedMs || 0) / 1000);
    $('gametime-sum-elapsed').textContent = gameTimeClock(total);

    const query = $('gametime-active-search').value.trim().toLowerCase();
    const sort = $('gametime-active-sort').value;
    const visible = sessions.filter(session => !query || (session.name || '').toLowerCase().includes(query) ||
      String(session.appId).includes(query)).map(session => {
        const elapsed = gameTimeElapsed(session);
        const duration = Number(session.durationSeconds) || 0;
        return { session, elapsed, duration, remaining: duration ? Math.max(0, duration - elapsed) : Infinity };
      });
    if (sort === 'remaining') visible.sort((a, b) => a.remaining - b.remaining || a.session.appId - b.session.appId);
    if (sort === 'elapsed') visible.sort((a, b) => b.elapsed - a.elapsed || a.session.appId - b.session.appId);
    const empty = $('gametime-empty');
    empty.hidden = visible.length > 0;
    empty.textContent = sessions.length ? dict.gameTimeNoMatches : dict.gameTimeEmpty;
    const keep = new Set(visible.map(item => String(item.session.appId)));
    const cards = new Map();
    for (const card of [...host.children]) {
      if (!keep.has(card.dataset.appId)) card.remove();
      else cards.set(card.dataset.appId, card);
    }
    const percent = new Intl.NumberFormat(document.documentElement.lang, { style: 'percent', maximumFractionDigits: 1 });
    visible.forEach(({ session, elapsed, duration, remaining }, index) => {
      const id = Number(session.appId);
      let card = cards.get(String(id));
      if (!card) {
        card = document.createElement('article');
        card.className = 'gametime-session';
        card.dataset.appId = String(id);
        card.innerHTML = `<img class="gametime-session-cover" loading="lazy" decoding="async" alt="" onerror="this.hidden=true" />
          <div class="gametime-session-main"><div class="gametime-session-heading">
          <label><input class="gametime-session-choice" type="checkbox" data-gametime-choice="${id}" /></label>
          <strong class="gametime-session-name"></strong><span class="gametime-session-status"></span></div>
          <small class="gametime-session-id">AppID ${id}</small>
          <div class="gametime-session-metrics"><div><small></small><b class="gametime-steam-total"></b></div>
          <div><small></small><b class="gametime-elapsed"></b></div><div><small></small><b class="gametime-goal"></b></div>
          <div><small></small><b class="gametime-remaining"></b></div></div>
          <div class="gametime-session-progress"><div class="gametime-progress" role="progressbar"><span></span></div><b></b></div>
          <small class="gametime-footnote"></small></div>
          <div class="gametime-session-actions">
          <button class="btn-outline" type="button" data-gametime-edit="target"></button>
          <button class="btn-outline" type="button" data-gametime-edit="extend"></button>
          <button class="btn-outline farm-stop" type="button" data-game-time-stop="${id}"></button></div>`;
        card.querySelector('.gametime-session-cover').src = coverUrl(id);
      }
      if (host.children[index] !== card) host.insertBefore(card, host.children[index] || null);
      const q = selector => card.querySelector(selector);
      const name = session.name || ('AppID ' + id);
      const confirmed = gameTimeGamesById.get(id)?.playtimeMinutes ?? session.confirmedMinutesAtStart;
      const goal = Number(session.targetHours) || 0;
      const isRunning = session.status === 'Running';
      const progress = goal ? Math.min(1, ((session.goalBaseSeconds || 0) + Math.max(0, elapsed - (session.goalAnchorSeconds || 0))) / (goal * 3600))
        : duration ? Math.min(1, elapsed / duration) : 0;
      const labels = card.querySelectorAll('.gametime-session-metrics small');
      [dict.gameTimeSteamTotal, dict.gameTimeSessionElapsed, dict.gameTimeTargetMode, goal ? dict.gameTimeEstimatedRemaining : dict.gameTimeRemaining]
        .forEach((label, index) => { if (labels[index].textContent !== label) labels[index].textContent = label; });
      q('.gametime-session-name').textContent = name;
      q('.gametime-session-status').textContent = gameTimeLabel(gameTimeStatusLabels, canStop(session) ? session.status : 'Stopping');
      q('.gametime-session-status').dataset.starting = String(!isRunning);
      q('.gametime-steam-total').textContent = gameTimeConfirmedDuration(confirmed);
      q('.gametime-elapsed').textContent = isRunning ? gameTimeClock(elapsed) : '—';
      q('.gametime-goal').textContent = goal ? gameTimeConfirmedDuration(goal * 60) : duration ? gameTimeClock(duration) : dict.gameTimeSessionUnlimited;
      q('.gametime-remaining').textContent = !isRunning ? '—' : Number.isFinite(remaining) ? gameTimeClock(remaining) : dict.gameTimeSessionUnlimited;
      q('.gametime-session-progress').hidden = !duration;
      q('.gametime-session-progress b').textContent = percent.format(progress);
      q('.gametime-progress').setAttribute('aria-valuenow', String(Math.round(progress * 100)));
      q('.gametime-progress span').style.width = progress * 100 + '%';
      q('.gametime-footnote').textContent = goal ? dict.gameTimeTargetNote : confirmed == null ? dict.gameTimeNoPlaytime : dict.gameTimeSteamLag;
      const choice = q('[data-gametime-choice]');
      choice.setAttribute('aria-label', name);
      choice.checked = gameTimeSelectedSessions.has(id);
      choice.disabled = !canStop(session);
      const edit = q('[data-gametime-edit="target"]');
      edit.textContent = dict.gameTimeChangeGoal;
      edit.disabled = !isRunning || !canStop(session) || session.editing || confirmed == null;
      const extend = q('[data-gametime-edit="extend"]');
      extend.textContent = dict.gameTimeExtend;
      extend.disabled = !isRunning || !canStop(session) || session.editing || goal > 0 || !duration;
      q('[data-game-time-stop]').textContent = dict.gameTimeStop;
      q('[data-game-time-stop]').disabled = !canStop(session);
    });
  }
  $('gametime-search').addEventListener('input', renderGameTimePicker);
  $('gametime-picker').addEventListener('change', e => {
    const checkbox = e.target.closest('[data-game-time-select]');
    if (!checkbox) return;
    const appId = Number(checkbox.dataset.gameTimeSelect) || 0;
    if (!appId) return;
    if (checkbox.checked) {
      gameTimeView.selectedGames.add(appId);
      const saved = gameTimeRetrySettings.get(appId) || gameTimeLastSettings.get(appId);
      if (saved && !gameTimeView.perGame[appId]) gameTimeView.perGame[appId] = { ...saved };
    }
    else gameTimeView.selectedGames.delete(appId);
    renderGameTimePicker();
  });
  $('gametime-sort').addEventListener('change', e => { gameTimeView.sort = e.target.value; renderGameTimePicker(); });
  $('gametime-add').addEventListener('click', () => {
    for (const [id, settings] of gameTimeRetrySettings) {
      if (!gameTimeView.games.some(game => Number(game.appId) === id) ||
          gameTimeView.sessions.some(session => Number(session.appId) === id)) continue;
      gameTimeView.selectedGames.add(id);
      if (!gameTimeView.perGame[id]) gameTimeView.perGame[id] = settings;
    }
    $('gametime-dialog-account').textContent = gameTimeView.account ? `${currentDict().gameTimeSteamOnline} · ${gameTimeView.account}` : currentDict().gameTimeSteamOffline;
    $('gametime-add-modal').hidden = false;
    renderGameTimePicker();
    $('gametime-search').focus();
  });
  const closeGameTimeDialog = () => { $('gametime-add-modal').hidden = true; gameTimeView.selectedGames.clear(); gameTimeView.perGame = {}; renderGameTimePicker(); };
  $('gametime-dialog-close').addEventListener('click', closeGameTimeDialog);
  $('gametime-dialog-cancel').addEventListener('click', closeGameTimeDialog);
  $('gametime-add-modal').addEventListener('click', e => { if (e.target === $('gametime-add-modal')) closeGameTimeDialog(); });
  $('gametime-mode-time').addEventListener('click', () => {
    gameTimeView.mode = 'time'; $('gametime-time-options').hidden = false; $('gametime-custom-wrap').hidden = gameTimeView.duration !== 'custom'; $('gametime-target-wrap').hidden = true;
    $('gametime-mode-time').classList.add('selected'); $('gametime-mode-time').setAttribute('aria-pressed', 'true');
    $('gametime-mode-target').classList.remove('selected'); $('gametime-mode-target').setAttribute('aria-pressed', 'false');
  });
  $('gametime-mode-target').addEventListener('click', () => {
    gameTimeView.mode = 'target'; $('gametime-time-options').hidden = true; $('gametime-custom-wrap').hidden = true; $('gametime-target-wrap').hidden = false;
    $('gametime-mode-target').classList.add('selected'); $('gametime-mode-target').setAttribute('aria-pressed', 'true');
    $('gametime-mode-time').classList.remove('selected'); $('gametime-mode-time').setAttribute('aria-pressed', 'false');
  });
  $('gametime-duration-options').addEventListener('click', e => {
    const button = e.target.closest('[data-game-time-duration]'); if (!button) return;
    gameTimeView.duration = button.dataset.gameTimeDuration;
    $('gametime-duration-options').querySelectorAll('[data-game-time-duration]').forEach(item => item.classList.toggle('selected', item === button));
    $('gametime-custom-wrap').hidden = gameTimeView.duration !== 'custom';
  });
  $('gametime-selected-configs').addEventListener('change', e => {
    const select = e.target.closest('[data-game-time-option]');
    if (!select) return;
    const id = Number(select.dataset.gameTimeOption), mode = select.value;
    if (mode === 'common') delete gameTimeView.perGame[id];
    else gameTimeView.perGame[id] = { ...(gameTimeView.perGame[id] || { minutes: 60, target: '' }), mode };
    renderGameTimeSelectedConfigs();
  });
  $('gametime-selected-configs').addEventListener('input', e => {
    const custom = e.target.closest('[data-game-time-custom]');
    const target = e.target.closest('[data-game-time-target]');
    if (custom) gameTimeView.perGame[Number(custom.dataset.gameTimeCustom)] = { ...gameTimeView.perGame[Number(custom.dataset.gameTimeCustom)], minutes: custom.value };
    if (target) gameTimeView.perGame[Number(target.dataset.gameTimeTarget)] = { ...gameTimeView.perGame[Number(target.dataset.gameTimeTarget)], target: target.value };
  });
  function readGameTimeCommands(ids) {
    const commands = [];
    for (const appId of ids) {
      const individual = gameTimeView.perGame[appId];
      const override = individual && individual.mode !== 'common' ? individual : null;
      const duration = override ? override.mode : gameTimeView.duration;
      const effectiveMode = override ? (override.mode === 'target' ? 'target' : 'time') : gameTimeView.mode;
      const requiresTarget = effectiveMode === 'target';
      const targetHours = requiresTarget ? String(override ? override.target : $('gametime-target-hours').value).trim() : '';
      const minutes = duration === 'custom' && !requiresTarget
        ? Number(override ? override.minutes : $('gametime-custom-minutes').value) : null;
      const durationSeconds = requiresTarget ? 0 : minutes === null ? Number(duration) : minutes * 60;
      const valid = requiresTarget
        ? /^\d+(?:\.\d+)?$/.test(targetHours) && Number(targetHours) > 0 && Number(targetHours) <= 100000
        : minutes !== null ? Number.isInteger(minutes) && minutes >= 1 && minutes <= 43200
          : ['0', '3600', '10800', '28800', '43200', '86400'].includes(duration);
      if (!valid) {
        const name = gameTimeView.games.find(game => Number(game.appId) === appId)?.name || String(appId);
        const en = document.documentElement.lang === 'en';
        const message = requiresTarget
          ? (en ? 'Enter a valid Steam playtime goal.' : 'Укажите корректную цель Steam.')
          : (en ? 'Enter a duration between 1 and 43200 minutes.' : 'Укажите длительность от 1 до 43 200 минут.');
        toast('warn', name + ' · ' + message);
        return;
      }
      commands.push(requiresTarget ? { appId, mode: 'target', targetHours }
        : durationSeconds === 0 ? { appId, mode: 'unlimited' } : { appId, mode: 'duration', durationSeconds });
    }
    return commands;
  }

  function submitGameTimeBatch(commands) {
    if (!commands?.length || !gameTimeView.steamConnected || gameTimeView.busy || gameTimeBatches.size) return;
    const sequence = ++gameTimeRequestSequence;
    const requestId = globalThis.crypto?.randomUUID?.() || ('batch-' + Date.now().toString(36) + '-' + sequence);
    const account = gameTimeView.account;
    gameTimeBatches.set(requestId, { account, games: commands });
    for (const game of commands) gameTimeRetrySettings.delete(game.appId);
    gameTimeLastBatch = gameTimeLastBatch.filter(item => !commands.some(game => game.appId === Number(item.AppId)));
    $('gametime-add-modal').hidden = true;
    gameTimeView.selectedGames.clear();
    gameTimeView.perGame = {};
    renderGameTimeStartButton();
    applyGameTimeBatchProgress({ requestId, account, resolved: 0, total: commands.length });
    send('gameTimeStartBatch', { requestId, sequence, account, games: commands });
  }
  const eligibleGameTimeIds = ids => Array.from(ids).filter(id => gameTimeGamesById.has(id) &&
    !gameTimeView.sessions.some(session => Number(session.appId) === id));
  $('gametime-start').addEventListener('click', () =>
    submitGameTimeBatch(readGameTimeCommands(eligibleGameTimeIds(gameTimeView.selectedGames))));

  $('gametime-preset-save').addEventListener('click', () => {
    const name = $('gametime-preset-name').value.trim();
    if (!name) { $('gametime-preset-name').focus(); return; }
    const games = readGameTimeCommands(eligibleGameTimeIds(gameTimeView.selectedGames));
    if (games?.length) send('gameTimePresetSave', { account: gameTimeView.account, name, games });
  });
  const selectedGameTimeSet = () => {
    const value = $('gametime-preset-select').value;
    return value === '' ? null : gameTimePresets[Number(value)];
  };
  $('gametime-preset-load').addEventListener('click', () => {
    const preset = selectedGameTimeSet();
    if (!preset) return;
    gameTimeView.selectedGames.clear();
    gameTimeView.perGame = {};
    for (const game of preset.Games) {
      const id = Number(game?.AppId);
      if (!eligibleGameTimeIds([id]).length) continue;
      const option = storedGameTimeOption(game);
      if (!option) continue;
      gameTimeView.selectedGames.add(id);
      gameTimeView.perGame[id] = option;
    }
    $('gametime-preset-name').value = preset.Name;
    renderGameTimePicker();
  });
  $('gametime-preset-delete').addEventListener('click', () => {
    const preset = selectedGameTimeSet();
    if (preset) send('gameTimePresetDelete', { account: gameTimeView.account, name: preset.Name });
  });

  function retryGameTime(ids) {
    const commands = [];
    for (const appId of eligibleGameTimeIds(ids)) {
      const option = gameTimeLastSettings.get(appId) || gameTimeRetrySettings.get(appId);
      if (!option) continue;
      commands.push(option.mode === 'target' ? { appId, mode: 'target', targetHours: option.target }
        : option.mode === '0' ? { appId, mode: 'unlimited' } : { appId, mode: 'duration', durationSeconds: Number(option.minutes) * 60 });
    }
    submitGameTimeBatch(commands);
  }
  $('gametime-results').addEventListener('click', event => {
    const button = event.target.closest('button');
    if (!button || button.disabled) return;
    if (button.hasAttribute('data-gametime-retry-errors')) {
      retryGameTime([...gameTimeResults].filter(([, item]) => ['Failed', 'TimedOut'].includes(item.Status)).map(([id]) => id));
    } else if (button.dataset.gametimeRetry) retryGameTime([Number(button.dataset.gametimeRetry)]);
  });

  $('gametime-active-search').addEventListener('input', renderGameTimeClock);
  $('gametime-active-sort').addEventListener('change', renderGameTimeClock);
  $('gametime-sessions').addEventListener('change', event => {
    const input = event.target.closest('[data-gametime-choice]');
    if (!input) return;
    const id = Number(input.dataset.gametimeChoice);
    if (input.checked) gameTimeSelectedSessions.add(id); else gameTimeSelectedSessions.delete(id);
    renderGameTimeClock();
  });
  $('gametime-sessions').addEventListener('click', event => {
    const stop = event.target.closest('[data-game-time-stop]');
    if (stop && !stop.disabled) {
      const appId = Number(stop.dataset.gameTimeStop);
      gameTimeStopsPending.add(appId);
      renderGameTimeClock();
      send('gameTimeStop', { appId, account: gameTimeView.account });
      return;
    }
    const edit = event.target.closest('[data-gametime-edit]');
    if (!edit || edit.disabled) return;
    const appId = Number(edit.closest('[data-app-id]').dataset.appId);
    const session = gameTimeView.sessions.find(item => Number(item.appId) === appId);
    if (!session) return;
    const mode = edit.dataset.gametimeEdit;
    const extend = mode === 'extend';
    const dict = currentDict();
    const modal = $('gametime-edit-dialog');
    modal.dataset.appId = String(appId);
    modal.dataset.account = gameTimeView.account;
    modal.dataset.mode = mode;
    $('gametime-edit-title').textContent = extend ? dict.gameTimeExtend : dict.gameTimeChangeGoal;
    $('gametime-edit-game').textContent = session.name || ('AppID ' + appId);
    $('gametime-edit-label').textContent = extend ? dict.gameTimeCustomMinutes : dict.gameTimeTarget;
    const input = $('gametime-edit-value');
    input.min = extend ? '1' : '0.01';
    input.max = extend ? '43200' : '100000';
    input.step = extend ? '1' : 'any';
    input.value = extend ? '60' : session.targetHours || '';
    modal.showModal();
    input.focus();
  });
  $('gametime-edit-cancel').addEventListener('click', () => $('gametime-edit-dialog').close());
  $('gametime-edit-form').addEventListener('submit', event => {
    event.preventDefault();
    const modal = $('gametime-edit-dialog');
    const { appId, account, mode } = modal.dataset;
    if (account !== gameTimeView.account) { modal.close(); return; }
    const value = $('gametime-edit-value').value;
    send('gameTimeEdit', { appId: Number(appId), account, mode, ...(mode === 'extend' ? { minutes: value } : { targetHours: value }) });
    modal.close();
  });
  $('gametime-stop-selected').addEventListener('click', () => {
    const appIds = [...gameTimeSelectedSessions].filter(id => !gameTimeStopsPending.has(id) &&
      gameTimeView.sessions.some(session => Number(session.appId) === id && session.status !== 'Stopping'));
    if (!appIds.length) return;
    for (const id of appIds) gameTimeStopsPending.add(id);
    renderGameTimeClock();
    send('gameTimeStopSelected', { appIds, account: gameTimeView.account });
  });
  $('gametime-stop-all').addEventListener('click', () => {
    if ($('gametime-stop-all').disabled) return;
    gameTimeStopAllPending = true;
    renderGameTimeClock();
    send('gameTimeStopAll', { account: gameTimeView.account });
  });
  $('gametime-tray').addEventListener('click', () => send('gameTimeTray'));

  let steamActivity = null;
  let steamWaitCancellation = false;
  function renderSteamActivity(view, canCancel) {
    if (view) {
      const wasPending = farmStartPending();
      if (steamActivity?.view.Account === view.Account && view.Observed < steamActivity.view.Observed) return;
      if (steamActivity?.view.Kind !== view.Kind || steamActivity.view.Since !== view.Since)
        steamWaitCancellation = false;
      steamActivity = { view, canCancel };
      if (wasPending !== farmStartPending()) updateAsfButtons();
    }
    const current = steamActivity?.view;
    if (!current) return;
    const english = document.documentElement.lang === 'en';
    const labels = {
      idle: ['Steam подключён', 'Steam connected', 'Нет активных операций', 'No active operations'],
      farm: ['Фарм карточек ASF', 'ASF card farming', 'Фарм активен', 'Farming active'],
      sam: ['Активная операция SAM', 'SAM operation in progress', 'Работа с достижениями', 'Working on achievements'],
      gameTimeStarting: ['Запуск игрового времени…', 'Starting playtime…', 'Ожидаем подтверждения Steam', 'Waiting for Steam'],
      gameTimeError: ['Ошибка игрового времени', 'Playtime error', '', ''],
      gameTime: ['Игровое время', 'Playtime session', 'SAM удерживает игровой контекст Steam', 'SAM is holding a Steam game context'],
      toSam: ['Переключение на SAM…', 'Switching to SAM…', '', ''],
      toAsf: ['Переключение на ASF…', 'Switching to ASF…', '', ''],
      occupied: ['Ожидание освобождения аккаунта Steam', 'Waiting for Steam to release the account', 'Steam ещё не завершил предыдущую игровую сессию. Фарм начнётся автоматически после освобождения аккаунта.', 'Steam is still closing the previous game session. Farming will begin automatically when the account is free.'],
      preparing: ['Проверка очереди фарма', 'Checking the farming queue', 'ASF проверяет очередь. Фарм начнётся автоматически.', 'ASF is checking its queue. Farming will start automatically.'],
      paused: ['ASF на паузе', 'ASF paused', 'Фарм приостановлен', 'Farming is paused'],
      reconnecting: ['Восстановление соединения', 'Reconnecting', 'ASF восстанавливает подключение к Steam', 'ASF is reconnecting to Steam'],
      lost: ['Связь со Steam потеряна', 'Steam connection lost', 'Фарм не подтверждён', 'Farming is unconfirmed'],
      offline: ['Интернет недоступен', 'Internet unavailable', 'Ожидается восстановление соединения', 'Waiting for the connection to return'],
      error: ['Ошибка подключения', 'Connection error', 'SAM не получил актуальное состояние ASF', 'SAM could not read the current ASF state'],
      connected: ['ASF подключён к Steam', 'ASF connected to Steam', 'Фарм пока не подтверждён', 'Farming has not started yet'],
      checking: ['Проверяем состояние Steam', 'Checking Steam status', 'Ожидается актуальный статус', 'Waiting for a fresh status'],
      disconnected: ['Steam не подключён', 'Steam disconnected', '', '']
    };
    const kind = current.Kind === 'gameTime' ? 'gameTime'
      : Date.now() - current.Observed > 12000 ? 'checking' : current.Kind;
    const label = labels[kind] || labels.checking;
    const elapsed = ['toSam', 'toAsf'].includes(kind) && kind === current.Kind && Number.isFinite(current.Since)
      ? Math.max(0, Math.floor((Date.now() - current.Since) / 1000)) : null;
    const counter = elapsed === null || elapsed <= 10 ? '' : ' — ' + String(Math.floor(elapsed / 60)).padStart(2, '0') + ':' + String(elapsed % 60).padStart(2, '0');
    $('steam-card').dataset.activity = kind;
    const title = $('steam-activity');
    if (title.textContent !== label[english ? 1 : 0] + counter) title.textContent = label[english ? 1 : 0] + counter;
    const detail = $('steam-activity-detail');
    const switchPhase = current.Phase || 'checking';
    const switchReasons = {
      toSam: english ? 'Waiting for ASF to stop farming and release the Steam session.' : 'Ожидается остановка фарма ASF и освобождение Steam-сессии.',
      sam: english ? 'SAM is still finishing its Steam operation and releasing the session.' : 'SAM завершает операцию Steam и освобождает сессию.',
      occupied: english ? 'Steam has not released the account yet; ASF is waiting for the session to become available.' : 'Steam ещё не освободил аккаунт; ASF ждёт доступности сессии.',
      preparing: english ? 'ASF is checking the farming queue after the session was released.' : 'После освобождения сессии ASF проверяет очередь фарма.',
      connected: english ? 'ASF is connected to Steam but has not confirmed farming yet.' : 'ASF подключён к Steam, но ещё не подтвердил начало фарма.',
      idle: english ? 'Waiting for ASF to report its current farming state.' : 'Ожидается, когда ASF сообщит актуальное состояние фарма.',
      reconnecting: english ? 'ASF is reconnecting to Steam.' : 'ASF восстанавливает подключение к Steam.',
      lost: english ? 'ASF has lost its Steam connection and is waiting to reconnect.' : 'ASF потерял соединение со Steam и ожидает переподключения.',
      offline: english ? 'The internet connection is unavailable.' : 'Нет подключения к интернету.',
      checking: english ? 'Waiting for a fresh ASF status from IPC.' : 'Ожидается актуальный статус ASF от IPC.',
      error: english ? 'ASF status could not be read; check the IPC error above.' : 'Не удалось прочитать состояние ASF; проверьте ошибку IPC выше.'
    };
    detail.textContent = ['toSam', 'toAsf'].includes(kind) && elapsed !== null && elapsed > 10
      ? switchReasons[kind === 'toSam' ? 'toSam' : switchPhase] || (english ? 'Waiting for ASF to confirm the farming state.' : 'Ожидается подтверждение состояния фарма от ASF.')
      : label[english ? 3 : 2];
    if (kind === 'gameTime' && current.GameName && Number.isFinite(current.Since))
      detail.textContent = current.GameName + ' · ' + gameTimeClock(
        gameTimeView.categoryRunning && gameTimeView.account === current.Account
          ? ((gameTimeView.categoryElapsedMs || 0) + Math.max(0, performance.now() - gameTimeCategoryAnchor)) / 1000
          : (Date.now() - current.Since) / 1000);
    if (kind === 'gameTimeError') detail.textContent = current.Detail || '';
    detail.hidden = !detail.textContent;
    const cancel = $('steam-activity-cancel');
    cancel.hidden = kind !== current.Kind || !steamActivity.canCancel;
    cancel.disabled = asfBusy || steamWaitCancellation;
    cancel.textContent = kind === 'preparing'
      ? (english ? 'Cancel start' : 'Отменить запуск')
      : (english ? 'Cancel wait' : 'Отменить ожидание');
    renderFarmToolbar();
  }

  function cancelSteamWait() {
    const current = steamActivity?.view;
    if (!current || !steamActivity.canCancel || asfBusy || steamWaitCancellation ||
        Date.now() - current.Observed > 12000) return;
    steamWaitCancellation = true;
    if (Number.isFinite(current.FarmWaitSince)) requestAsf('asfCancelWait', { since: String(current.FarmWaitSince) });
    else if (current.Kind === 'toSam') send('cancelSteamWait');
    renderSteamActivity();
    renderFarmToolbar();
  }
  $('steam-activity-cancel').onclick = cancelSteamWait;
  $('farm-cancel').onclick = cancelSteamWait;
  let elapsedTick = 0;
  let lastElapsedWall = Date.now();
  function updateElapsedStatus() {
    renderSteamActivity();
    const nowWall = Date.now();
    const clockJump = nowWall - lastElapsedWall > 2500 || nowWall < lastElapsedWall;
    if (!document.hidden && gameTimeView.sessions.length &&
        (clockJump || performance.now() - gameTimeLastSync >= 30000)) {
      gameTimeLastSync = performance.now();
      send('gameTimeSync');
    }
    lastElapsedWall = nowWall;
    if (!document.hidden && state.page === 'gametime' && !clockJump) renderGameTimeClock();
    renderAsfLiveStatus();
    if (farmDashboardSnapshot && Date.now() - farmDashboardSnapshot.received > 12000) {
      farmDashboardSnapshot = null;
      farmObservedAt = null;
      renderFarmDashboard();
    } else renderFarmClock();
    renderFarmToolbar();
    const now = Date.now();
    elapsedTick = window.setTimeout(updateElapsedStatus, Math.max(25, 1000 - (now % 1000)));
  }
  window.addEventListener('pagehide', () => clearTimeout(elapsedTick));
  window.addEventListener('pageshow', event => { if (event.persisted) updateElapsedStatus(); });
  updateElapsedStatus();

  function farmStartPending() {
    const view = steamActivity?.view;
    return view?.Account === asfAccount && Number.isFinite(view.FarmWaitSince);
  }

  function renderFarmToolbar() {
    const dict = currentDict();
    const account = state.shell.steamId || '';
    const data = farmDashboardSnapshot?.key === account && Date.now() - farmDashboardSnapshot.received <= 12000
      ? farmDashboardSnapshot : null;
    const prompt = data?.snapshot;
    const view = steamActivity?.view.Account === account && Date.now() - steamActivity.view.Observed <= 12000
      ? steamActivity.view : null;
    const progress = data?.launchProgress;
    const ipcReady = prompt?.Ipc ? prompt.Available : progress?.IpcReady || prompt?.Available;
    const queuedLaunch = 'Команда принята. Запускаем ASF.';
    const launching = progress?.IsPending || asfStatusText === queuedLaunch || (!ipcReady && data?.launch === queuedLaunch);
    const processOff = data?.process === 'ASF не запущен' || /^ASF завершён \(/.test(data?.process || '');
    const processRunning = ['ASF запущен из SAM', 'ASF уже запущен'].includes(data?.process);
    const failedLaunch = /^(ASF завершён \(PID \d+, код (?!0\))|Запуск ASF не подтверждён|Для запуска из SAM)/.test(data?.launch || '');
    const waiting = view && (['toSam', 'toAsf', 'occupied', 'preparing'].includes(view.Kind) ||
      Number.isFinite(view.FarmWaitSince));
    const auth = Boolean(asfPrompt?.Type > 0 || asfPrompt?.ContinueAvailable);
    const error = $('asf-status').dataset.tone === 'error';
    const connected = prompt?.Steam === 'Connected';
    let status = dict.farmAsfChecking;
    let detail = '';
    let tone = '';
    let action = '';
    let canStop = false;
    let retryLaunch = false;

    if (waiting) {
      status = $('steam-activity').textContent;
      detail = $('steam-activity-detail').textContent;
      if (steamActivity.canCancel) action = 'cancel';
      tone = 'pending';
    } else if (asfSwitchPending || asfBusy) {
      status = asfSwitchPending ? dict.farmConfirmSwitch
        : asfPendingCommand === 'asfStartProcess' ? dict.farmAsfStarting
        : asfPendingCommand === 'asfLoad' ? dict.farmAsfChecking : dict.farmWorking;
      tone = 'pending';
    } else if (asfDirty) {
      status = dict.farmSavingRequired;
      action = 'setup';
    } else if (auth) {
      status = dict.farmAuthRequired;
      action = 'auth';
      tone = 'pending';
    } else if (launching) {
      status = dict.farmAsfStarting;
      tone = 'pending';
    } else if (error || (failedLaunch && !ipcReady) || (data && !ipcReady && !processOff && (asfBoundBot || !processRunning)) ||
        ['error', 'offline', 'lost'].includes(view?.Kind)) {
      status = error || failedLaunch ? dict.farmAsfError
        : view?.Kind === 'offline' ? $('steam-activity').textContent : dict.farmAsfUnavailable;
      action = 'retry';
      retryLaunch = Boolean(processOff && !ipcReady && view?.Kind !== 'offline');
      tone = 'error';
    } else if ((ipcReady || processRunning) && (!account || !asfCanControl)) {
      status = account ? dict.farmSetupRequired : dict.farmSteamRequired;
      if (account) action = 'setup';
    } else if (connected && prompt.Farm === 'Farming') {
      status = dict.farmActive;
      action = 'pause';
      canStop = true;
      tone = 'active';
    } else if (connected && prompt.Farm === 'Paused') {
      status = dict.farmPaused;
      action = 'resume';
      canStop = true;
    } else if (processOff && !ipcReady) {
      status = dict.farmAsfOff;
      action = 'process';
    } else if (ipcReady && asfPrompt && (asfPrompt.CanStart || (connected && prompt.Farm === 'Idle'))) {
      status = dict.farmAsfReady;
      action = 'start';
    } else if (ipcReady && prompt?.KeepRunning === true && !connected) {
      status = dict.farmSigningIn;
      tone = 'pending';
    }

    const headline = $('farm-status');
    if (headline.textContent !== status) headline.textContent = status;
    headline.dataset.tone = tone;
    const explanation = $('farm-status-detail');
    if (explanation.textContent !== detail) explanation.textContent = detail;
    explanation.hidden = !detail;
    const steamStatus = $('farm-steam-status');
    const steamLabel = state.shell.steamConnected ? dict.farmConnected : dict.farmSteamOffline;
    if (steamStatus.textContent !== steamLabel) steamStatus.textContent = steamLabel;
    steamStatus.dataset.connected = String(Boolean(state.shell.steamConnected));
    $('asf-start-process').hidden = action !== 'process';
    $('farm-cancel').hidden = action !== 'cancel';
    $('farm-cancel').disabled = asfBusy || steamWaitCancellation;
    $('farm-setup').hidden = action !== 'setup' && action !== 'auth';
    $('farm-setup').textContent = action === 'auth' ? dict.farmSignIn : dict.farmSetup;
    $('farm-retry').hidden = action !== 'retry';
    $('farm-retry').dataset.launch = String(retryLaunch);
    $('farm-open-diagnostics').hidden = action !== 'retry';
    $('asf-actions').querySelectorAll('[data-asf-action]').forEach(button => {
      button.hidden = button.dataset.asfAction !== action && !(canStop && button.dataset.asfAction === 'stop');
    });
  }

  function updateAsfButtons() {
    renderAsfPrompt();
    $('asf-form').querySelectorAll('input, button').forEach(el => { el.disabled = asfBusy; });
    $('asf-create-fields').querySelectorAll('input, button').forEach(el => { el.disabled = asfBusy; });
    $('asf-save-simple').disabled = asfBusy;
    $('asf-check').disabled = asfBusy || asfDirty;
    const launchProgress = asfLiveSnapshot?.launchProgress;
    const waitingForIpc = Boolean(launchProgress?.IsPending && !launchProgress?.IpcReady);
    $('asf-start-process').disabled = asfBusy || asfDirty || waitingForIpc;
    $('asf-create-bot').disabled = asfBusy || asfDirty || Boolean(asfQueuedBotCreation);
    $('asf-stop-process').disabled = asfBusy;
    $('asf-browse').disabled = asfBusy;
    document.querySelectorAll('[data-asf-action]').forEach(el => {
      const action = el.dataset.asfAction;
      const connected = asfPrompt?.Steam === 'Connected';
      const available = asfPrompt?.Available && (action === 'start'
        ? asfPrompt.CanStart || (connected && asfPrompt.Farm !== 'Farming')
        : action === 'stop' || (connected && (action === 'resume' ? asfPrompt.Farm === 'Paused' : asfPrompt.Farm !== 'Paused')));
      el.title = !asfCanControl ? (document.documentElement.lang === 'en' ? 'Configure and bind an ASF bot first.' : 'Сначала настройте и привяжите бота ASF.')
        : !available ? (document.documentElement.lang === 'en' ? 'The bot is not ready for this action. Check the ASF and Steam status.' : 'Бот пока не готов к этому действию. Проверьте состояние ASF и Steam.') : '';
      el.disabled = asfBusy || asfSwitchPending || !asfCanControl || !available ||
        ((action === 'start' || action === 'resume') && farmStartPending());
    });
    renderFarmToolbar();
  }
  function requestAsf(command, data = {}) {
    if (asfBusy || asfSwitchPending || (command === 'asfControl' &&
        (data.action === 'start' || data.action === 'resume') && farmStartPending())) return;
    asfBusy = true;
    asfPendingCommand = command;
    updateAsfButtons();
    const startingBot = command === 'asfControl' && data.action === 'start';
    const pendingText = startingBot
      ? 'Запускаем бота. Если Steam запросит подтверждение входа, одобрите его в приложении Steam.'
      : 'Выполняется…';
    showAsfStatus(pendingText, 'pending');
    const requestId = asfRequestId = String(++asfRequestNumber);
    const finishWithoutReply = () => {
      clearTimeout(asfResponseTimer);
      asfBusy = false;
      asfPendingCommand = '';
      asfRequestId = '';
      asfCanControl = false;
      updateAsfButtons();
      showAsfStatus('Результат неизвестен. Проверьте статус ASF перед повтором команды.', 'error');
    };
    try {
      if (!window.chrome?.webview) {
        finishWithoutReply();
        return;
      }
      send(command, { ...data, requestId });
      // A confirmed handoff includes SAM cleanup before the normal bot command.
      asfResponseTimer = setTimeout(finishWithoutReply, data.stopCurrentSam || command === 'asfCreateBot' ? 115000 : 55000);
    } catch {
      finishWithoutReply();
    }
  }
  $('asf-bot').addEventListener('input', e => { if (!asfBoundBot) asfBotDraft = e.target.value; });
  $('asf-form').onsubmit = e => {
    e.preventDefault();
    saveAsfSettings();
  };
  function saveAsfSettings() {
    requestAsf('asfSave', { account: asfAccount, address: $('asf-address').value,
      executablePath: $('asf-executable').value, password: $('asf-password').value,
      bot: $('asf-bot').value, enabled: $('asf-enabled').checked,
      leaveRunningOnSamClose: $('asf-leave-running').checked });
  }
  $('asf-save-simple').onclick = saveAsfSettings;
  document.querySelectorAll('#view-asf .asf-step-connect input').forEach(el => el.addEventListener('input', () => {
    asfDirty = true;
    asfCanControl = false;
    updateAsfButtons();
    showAsfStatus('Сохраните эти настройки перед проверкой и созданием бота.');
  }));
  $('asf-form').addEventListener('input', () => {
    asfDirty = true;
    asfCanControl = false;
    updateAsfButtons();
    showAsfStatus('Сохраните изменения перед проверкой и запуском.');
  });
  $('asf-check').onclick = () => send('asfCheck');
  function showFarmSettings(open) {
    const panel = $('asf-settings-panel');
    const gear = $('asf-settings-toggle');
    if (!open) { clearAsfSecrets(); updateAsfButtons(); }
    panel.hidden = !open;
    gear.setAttribute('aria-expanded', String(open));
    if (open) $('farm-settings-title').focus();
    else gear.focus();
  }
  $('asf-settings-toggle').onclick = () => showFarmSettings($('asf-settings-panel').hidden);
  $('asf-settings-close').onclick = () => showFarmSettings(false);
  $('farm-setup').onclick = () => showFarmSettings(true);
  $('farm-open-diagnostics').onclick = () => {
    $('farm-diagnostics').open = true;
    $('farm-diagnostics').querySelector('summary').focus();
  };
  $('farm-retry').onclick = () => {
    if (asfBusy || asfSwitchPending || asfDirty) return;
    if ($('farm-retry').dataset.launch === 'true') requestAsf('asfStartProcess');
    else {
      showAsfStatus(asfStatusText);
      send('asfCheck');
    }
  };
  $('asf-create-bot').onclick = async () => {
    if (asfBusy) return;
    if (asfDirty) { toast('warn', document.documentElement.lang === 'en' ? 'Save ASF settings first.' : 'Сначала сохраните настройки ASF.'); return; }
    if (!asfAccount || !$('asf-same-account').checked || !$('asf-steam-login').value.trim() || !$('asf-steam-password').value) {
      toast('warn', document.documentElement.lang === 'en' ? 'Enter the login and password and confirm the account.' : 'Введите логин и пароль и подтвердите аккаунт.'); return;
    }
    const account = asfAccount;
    const boundBot = asfBoundBot;
    if (await confirmModal(d => ['ASF', boundBot ? d.asfUpdateConfirm : d.asfCreateConfirm])) {
      if (asfBusy || asfDirty || asfAccount !== account || asfBoundBot !== boundBot || !$('asf-same-account').checked || !$('asf-steam-password').value) return;
      const password = $('asf-steam-password').value;
      const request = { account: asfAccount, bot: $('asf-bot').value,
        steamLogin: $('asf-steam-login').value.trim(), steamPassword: password, confirmedAccount: true };
      const progress = asfLiveSnapshot?.launchProgress;
      if (progress?.IsPending && !progress.IpcReady) {
        asfQueuedBotCreation = request;
        expireCredentials();
        updateAsfButtons();
        showAsfStatus(currentDict().asfQueuedCreate, 'pending');
        return;
      }
      requestAsf('asfCreateBot', request);
      clearAsfSecrets();
    } else clearAsfSecrets();
  };
  function renderAsfPrompt() {
    const prompt = asfPrompt || {};
    const english = document.documentElement.lang === 'en';
    const type = prompt.Type;
    const deviceFallback = type === 7 && prompt.Stopped;
    const message = deviceFallback
      ? (english ? 'The login attempt ended. Enter the code from the Steam app.' : 'Попытка входа завершилась. Введите код из приложения Steam.')
      : type === 3 ? (english ? 'Enter the Steam Guard code from your email.' : 'Введите код Steam Guard из письма.')
      : type === 5 ? (english ? 'Enter the Steam Guard code from the mobile app.' : 'Введите код Steam Guard из приложения.')
      : type === 7 ? (english ? 'Approve the sign-in in the Steam app, then confirm here.' : 'Подтвердите вход в приложении Steam, затем сообщите об этом здесь.')
      : type > 0 ? (english ? 'ASF requests another type of input. Check ASF settings.' : 'ASF запрашивает другой тип ввода. Проверьте настройки ASF.')
      : (english ? 'ASF accepted the input. Continue the sign-in.' : 'ASF принял ввод. Продолжите вход.');
    $('asf-auth-panel').hidden = !(type > 0 || prompt.ContinueAvailable);
    $('asf-auth-message').textContent = type > 0 && !prompt.Available
      ? (english ? 'Waiting for ASF IPC. The last Steam Guard request is shown below.' : 'Ожидание IPC. Ниже показан последний запрос Steam Guard.') + ' ' + message
      : message;
    $('asf-code-fields').hidden = type !== 3 && type !== 5 && !deviceFallback;
    $('asf-device-fields').hidden = type !== 7 || deviceFallback;
    $('asf-device-confirm').hidden = !prompt.CanConfirmDevice;
    $('asf-device-code').hidden = !prompt.CanConfirmDevice;
    $('asf-auth-continue').hidden = !prompt.ContinueAvailable;
    $('asf-auth-continue').textContent = english ? 'Continue sign-in' : 'Продолжить вход';
    $('asf-device-confirm').textContent = english ? 'I approved in Steam' : 'Подтвердил в Steam';
    $('asf-device-code').textContent = english ? 'Use a code' : 'Ввести код';
    for (const id of ['asf-input-value', 'asf-submit-input', 'asf-device-confirm', 'asf-device-code', 'asf-auth-continue'])
      $(id).disabled = asfBusy || !prompt.Available;
  }

  function sendAsfInput(value) {
    if (asfBusy || !asfPrompt?.Available || !value) return;
    requestAsf('asfBotInput', { account: asfAccount, bot: $('asf-bot').value,
      inputType: String(asfPrompt.Type === 7 && asfPrompt.Stopped ? 5 : asfPrompt.Type), value });
    $('asf-input-value').value = '';
  }
  $('asf-submit-input').onclick = () => sendAsfInput($('asf-input-value').value.trim());
  $('asf-device-confirm').onclick = () => sendAsfInput('Y');
  $('asf-device-code').onclick = () => sendAsfInput('N');
  $('asf-auth-continue').onclick = () => {
    if (asfCanControl && asfPrompt?.Available && asfPrompt.CanStart && asfPrompt.ContinueAvailable)
      requestAsf('asfControl', { account: asfAccount, action: 'start' });
  };
  setInterval(() => send('asfAuthStatus'), 2000);
  window.addEventListener('focus', () => { if (state.shell.isGameMode) send('asfAuthStatus'); });
  $('asf-browse').onclick = () => { if (!asfBusy) send('asfBrowse'); };
  $('asf-start-process').onclick = () => requestAsf('asfStartProcess');
  $('asf-stop-process').onclick = async () => {
    const pending = asfLiveSnapshot?.launchProgress?.IsPending;
    if (await confirmModal(d => ['ASF', pending ? d.asfConfirmStopDuringInit : d.asfConfirmStopProcess])) {
      asfQueuedBotCreation = null;
      updateAsfButtons();
      requestAsf('asfStopProcess');
    }
  };
  $('asf-advanced').onclick = () => { if (!asfBusy) send('asfSettings'); };
  document.querySelectorAll('[data-asf-action]').forEach(button => {
    button.onclick = async () => {
      const action = button.dataset.asfAction;
      const account = asfAccount;
      const label = action === 'pause' ? 'asfBotPause' : 'asfBotStop';
      const switchingToFarm = action === 'start' || action === 'resume';
      if ((switchingToFarm || await confirmModal(d => ['ASF', d.asfConfirmBotAction.replace('{action}', d[label]).replace('{account}', account)])) && account === asfAccount)
        requestAsf('asfControl', { account, action });
    };
  });
  $('btn-run-sched').onclick = () => send('runScheduler');
  $('btn-refresh-game-stats').onclick = async () => {
    if (await confirmModal(d => ['Steam', d.refreshGameStatsConfirm])) send('refreshGameStats');
  };
  $('btn-apply-custom').onclick = () => send('applyPreset', { preset: 'custom', timer: $('custom-timer-input').value.trim() });
  $('custom-timer-input').onkeydown = e => { if (e.key === 'Enter') $('btn-apply-custom').click(); };

  $('btn-lock-selected').onclick = async () => {
    const count = state.achievements.filter(x => x.isSelected && x.isUnlocked).length;
    if (count === 0) { toast('warn', currentDict().selectUnlockedWarning); return; }
    if (await confirmModal(d => [d.confirmLockTitle, d.confirmLockBody.replace('{count}', count)])) {
      send('lockSelected');
    }
  };
  $('btn-reset-all').onclick = async () => {
    if (await confirmModal(d => [d.confirmResetTitle, d.confirmResetBody])) {
      send('resetAllStats');
    }
  };

  function delaySeconds(value) {
    if (value == null) return null;
    const parts = String(value).trim().split(':');
    if (parts.length !== 2 && parts.length !== 3) return null;
    if (parts.some(part => !/^\d+$/.test(part))) return null;
    const numbers = parts.map(Number);
    if (parts.length === 2 && numbers[1] >= 60) return null;
    if (parts.length === 3 && (numbers[1] >= 60 || numbers[2] >= 60)) return null;
    const seconds = parts.length === 2
      ? numbers[0] * 60 + numbers[1]
      : numbers[0] * 3600 + numbers[1] * 60 + numbers[2];
    return Number.isSafeInteger(seconds) && seconds <= 2147483647 ? seconds : null;
  }

  function exactTimeSeconds(value) {
    if (value == null) return -1;
    const text = String(value).trim();
    if (!text) return -1;
    const parts = text.split(':');
    if (parts.length !== 2 && parts.length !== 3) return null;
    if (parts.some(part => !/^\d+$/.test(part))) return null;
    const numbers = parts.map(Number);
    if (numbers[0] >= 24 || numbers[1] >= 60 || (parts.length === 3 && numbers[2] >= 60)) return null;
    return numbers[0] * 3600 + numbers[1] * 60 + (numbers[2] || 0);
  }

  function isValidDelay(value) {
    return delaySeconds(value) !== null;
  }

  function isValidExactTime(value) {
    return exactTimeSeconds(value) !== null;
  }

  function acknowledgeTimeInputDrafts(items) {
    items.forEach(item => {
      const delayKey = `delay:${item.apiName}`;
      const delayDraftSeconds = delaySeconds(state.timeInputDrafts.get(delayKey));
      const serverDelaySeconds = delaySeconds(item.delayText || '00:15');
      if (state.timeInputDrafts.has(delayKey) && delayDraftSeconds !== null
        && delayDraftSeconds === serverDelaySeconds)
        state.timeInputDrafts.delete(delayKey);
      const exactKey = `exact:${item.apiName}`;
      const exactDraftSeconds = exactTimeSeconds(state.timeInputDrafts.get(exactKey));
      const serverExactSeconds = exactTimeSeconds(item.exactTime || '');
      if (state.timeInputDrafts.has(exactKey) && exactDraftSeconds !== null
        && exactDraftSeconds === serverExactSeconds)
        state.timeInputDrafts.delete(exactKey);
    });
  }

  function commitTimeInput(input) {
    const delay = Boolean(input.dataset.delay);
    const apiName = delay ? input.dataset.delay : input.dataset.exact;
    const value = input.value.trim();
    const key = `${delay ? 'delay' : 'exact'}:${apiName}`;
    const pendingCommit = state.timeInputCommitTimers.get(key);
    if (pendingCommit) clearTimeout(pendingCommit);
    state.timeInputCommitTimers.delete(key);
    const valid = delay ? isValidDelay(value) : isValidExactTime(value);
    input.setAttribute('aria-invalid', String(!valid));
    if (!valid || input.dataset.committedValue === value) return;

    state.timeInputDrafts.set(key, value);
    send(delay ? 'setDelay' : 'setExactTime', { apiName, value });
    input.dataset.committedValue = value;
  }

  $('ach-tbody').addEventListener('focusin', e => {
    if (e.target.dataset.delay || e.target.dataset.exact)
      e.target.dataset.committedValue = e.target.value.trim();
  });
  $('ach-tbody').addEventListener('input', e => {
    const input = e.target;
    if (input.dataset.delay) {
      const key = `delay:${input.dataset.delay}`;
      state.timeInputDrafts.set(key, input.value);
      input.setAttribute('aria-invalid', String(input.value.trim().length > 0 && !isValidDelay(input.value)));
    } else if (input.dataset.exact) {
      const key = `exact:${input.dataset.exact}`;
      state.timeInputDrafts.set(key, input.value);
      input.setAttribute('aria-invalid', String(input.value.trim().length > 0 && !isValidExactTime(input.value)));
    }
    const key = input.dataset.delay ? `delay:${input.dataset.delay}` : input.dataset.exact ? `exact:${input.dataset.exact}` : null;
    if (key) {
      const pendingCommit = state.timeInputCommitTimers.get(key);
      if (pendingCommit) clearTimeout(pendingCommit);
      if (input.value.trim() && (input.dataset.delay ? isValidDelay(input.value) : isValidExactTime(input.value))) {
        state.timeInputCommitTimers.set(key, setTimeout(() => {
          state.timeInputCommitTimers.delete(key);
          commitTimeInput(input);
        }, 500));
      } else {
        state.timeInputCommitTimers.delete(key);
      }
    }
  });
  $('ach-tbody').addEventListener('change', e => {
    if (e.target.dataset.chk) send('toggleSelect', { apiName: e.target.dataset.chk, selected: e.target.checked });
    else if (e.target.dataset.delay || e.target.dataset.exact) commitTimeInput(e.target);
  });
  $('ach-tbody').addEventListener('focusout', e => {
    if (e.target.dataset.delay || e.target.dataset.exact) commitTimeInput(e.target);
  });
  $('ach-tbody').addEventListener('keydown', e => {
    if ((e.target.dataset.delay || e.target.dataset.exact) && e.key === 'Enter') {
      e.preventDefault();
      commitTimeInput(e.target);
      e.target.blur();
    }
  });

  $('btn-add-chain').onclick = () => send('addChainPlans');
  $('btn-add-chain-empty').onclick = () => send('addChainPlans');
  $('btn-clear-chain').onclick = () => send('clearChain');
  $('btn-start-chain').onclick = () => send('startChain');
  $('btn-pause-chain').onclick = () => send('pauseChain', { paused: !(state.chain && state.chain.paused) });
  $('btn-skip-chain').onclick = () => send('skipChainItem');
  $('btn-retry-failed').onclick = () => send('retryFailed');
  $('btn-save-schedule').onclick = () => send('saveSchedule', { name: $('schedule-name').value.trim(), mode: 'simple' });
  $('btn-create-simple').onclick = () => send('createSimpleSchedule', {
    appId: Number($('simple-game').value || 0),
    name: $('schedule-name').value.trim(),
    delay: $('simple-delay').value.trim()
  });

  $('set-lang').onchange = e => pushSettingsPatch({ language: e.target.value });
  $('btn-reset-settings').onclick = () => pushSettingsPatch({
    bgTheme: 'midnight',
    accentColor: '#3B82F6',
    fontFamily: 'Segoe UI',
    cornerRadius: '14,10',
    density: 'normal'
  });
  $('btn-open-backups').onclick = () => send('openBackupFolder');

  function setupResizablePanel(handleId, storageKey, cssProperty, minWidth, maxWidth, getStartWidth) {
    const handle = $(handleId);
    if (!handle) return;

    const root = document.documentElement;
    const savedWidth = Number(localStorage.getItem(storageKey));
    if (Number.isFinite(savedWidth) && savedWidth >= minWidth && savedWidth <= maxWidth)
      root.style.setProperty(cssProperty, `${savedWidth}px`);

    let startX = 0;
    let startWidth = 0;
    let active = false;
    handle.addEventListener('pointerdown', e => {
      e.preventDefault();
      startX = e.clientX;
      startWidth = getStartWidth();
      active = true;
      handle.setPointerCapture(e.pointerId);
    });
    handle.addEventListener('pointermove', e => {
      if (!active) return;
      const delta = e.clientX - startX;
      const width = Math.max(minWidth, Math.min(maxWidth, startWidth + (cssProperty === '--sidebar-width' ? delta : -delta)));
      root.style.setProperty(cssProperty, `${width}px`);
    });
    const finishResize = () => {
      if (!active) return;
      active = false;
      const width = parseFloat(getComputedStyle(root).getPropertyValue(cssProperty));
      if (Number.isFinite(width)) localStorage.setItem(storageKey, String(width));
    };
    handle.addEventListener('pointerup', finishResize);
    handle.addEventListener('pointercancel', finishResize);
    handle.addEventListener('keydown', e => {
      if (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight') return;
      e.preventDefault();
      const delta = (e.key === 'ArrowRight' ? 12 : -12) * (cssProperty === '--sidebar-width' ? 1 : -1);
      const width = Math.max(minWidth, Math.min(maxWidth, getStartWidth() + delta));
      root.style.setProperty(cssProperty, `${width}px`);
      localStorage.setItem(storageKey, String(width));
    });
  }

  setupResizablePanel('sidebar-resize-handle', 'sam-sidebar-width', '--sidebar-width', 180, 420,
    () => parseFloat(getComputedStyle($('app-sidebar')).width) || 236);
  setupResizablePanel('scheduler-resize-handle', 'sam-scheduler-side-width', '--scheduler-side-width', 260, 560,
    () => parseFloat(getComputedStyle($('scheduler-side')).width) || 360);

  document.addEventListener('keydown', e => {
    if (e.ctrlKey && e.key.toLowerCase() === 'f') {
      e.preventDefault();
      if (state.page === 'library') $('lib-search').focus();
      else if (state.page === 'achievements' && state.shell.isGameMode) $('ach-search').focus();
      else if (state.page === 'chains') $('scheduler-search').focus();
    } else if (e.key === 'Escape') {
      if (!$('confirm-modal').hidden) closeModal(false);
      else if (!$('gametime-add-modal').hidden) closeGameTimeDialog();
    }
  });

  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener('message', e => {
      const d = e.data;
      if (!d || !d.type) return;
      const dict = currentDict();
      switch (d.type) {
        case 'steamActivity': renderSteamActivity(d.activity, d.canCancel); break;
        case 'gameTimeLibrary': applyGameTimeLibrary(d); break;
        case 'gameTimeSessions': applyGameTimeSessions(d, false); break;
        case 'gameTimeSessionUpdate': applyGameTimeSessions(d, true); break;
        case 'gameTimeSummary': applyGameTimeSummary(d); break;
        case 'gameTimeBatchProgress': applyGameTimeBatchProgress(d); break;
        case 'gameTimePreferences': applyGameTimePreferences(d); break;
        case 'gameTimeStopAllResult': gameTimeStopAllPending = false; renderGameTimeClock(); break;
        case 'steamRecovery': applySteamRecovery(d); break;
        case 'gameTimeBatchResult': renderGameTimeBatchResult(d.result); break;
        case 'asfSnapshot': {
          if (asfBusy || d.revision < asfRevision || d.key !== (state.shell.steamId || '')) break;
          const now = Date.now();
          const sameFarm = farmDashboardSnapshot?.key === d.key && farmDashboardSnapshot?.bot === d.bot;
          farmObservedAt = d.snapshot.Steam === 'Connected' && d.snapshot.Farm === 'Farming'
            ? (sameFarm ? farmObservedAt ?? now : now) : null;
          farmDashboardSnapshot = { ...d, received: now };
          if (state.page === 'asf') renderFarmDashboard();
          if (state.page !== 'asf' || asfDirty) break;
          asfRevision = d.revision;
          applyAsfAccount(d.key, d.bot, d.Enabled);
          const prompt = d.snapshot;
          asfLiveSnapshot = d;
          renderAsfLiveStatus();
          if (d.launch && asfStatusText === 'Команда принята. Запускаем ASF.') showAsfStatus('');
          if (asfPrompt?.Type !== prompt.Type || asfPrompt?.Stopped !== prompt.Stopped)
            $('asf-input-value').value = '';
          if (prompt.LoginError && !prompt.Type && prompt.LoginError !== asfPrompt?.LoginError)
            showAsfStatus('ASF сообщил об ошибке входа: ' + prompt.LoginError, 'error');
          asfPrompt = prompt;
          updateAsfButtons();
          if (asfQueuedBotCreation && asfQueuedBotCreation.account === d.key &&
              d.launchProgress?.IpcReady && !asfBusy && !asfDirty) {
            const queued = asfQueuedBotCreation;
            asfQueuedBotCreation = null;
            requestAsf('asfCreateBot', queued);
            clearAsfSecrets();
          } else if (asfQueuedBotCreation && asfQueuedBotCreation.account === d.key &&
              d.launchProgress && !d.launchProgress.IsPending && !d.launchProgress.IpcReady) {
            asfQueuedBotCreation = null;
            showAsfStatus(currentDict().asfStoppedBeforeIpc, 'error');
            updateAsfButtons();
          }
          break;
        }
        case 'asfPage': {
          if ((d.requestId || '') !== asfRequestId) break;
          clearTimeout(asfResponseTimer);
          asfRequestId = '';
          if (d.revision !== undefined) asfRevision = Math.max(asfRevision, d.revision);
          const { key, Enabled, Address, ExecutablePath, LeaveRunningOnSamClose, bot, status, error,
            needsSwitchConfirmation, action, switchTicket, closeGameWindows } = d.data;
          asfBusy = false;
          steamWaitCancellation = false;
          renderSteamActivity();
          asfPrompt = null;
          if (key !== undefined && key !== (state.shell.steamId || '')) {
            updateAsfButtons();
            send('asfAuthStatus');
            break;
          }
          if (needsSwitchConfirmation) {
            asfSwitchPending = true;
            updateAsfButtons();
            showAsfStatus('');
            confirmModal(d => ['Steam', closeGameWindows > 0 ? d.asfCloseGameWindows : d.asfSwitchToFarm, d.asfSwitch]).then(approved => {
              asfSwitchPending = false;
              updateAsfButtons();
              if (approved && state.page === 'asf' && key === asfAccount && !asfDirty)
                requestAsf('asfControl', { account: key, action, stopCurrentSam: true, switchTicket });
              else send('asfAuthStatus');
            });
            break;
          }
          if (!error) {
            asfDirty = false;
            applyAsfAccount(key, bot, Enabled);
            $('asf-address').value = Address;
            $('asf-executable').value = ExecutablePath || '';
            $('asf-enabled').checked = Enabled;
            $('asf-leave-running').checked = Boolean(LeaveRunningOnSamClose);
            $('asf-password').value = '';
          }
          if (asfPendingCommand === 'asfCreateBot' && /^(Бот сохранён|Конфигурация бота обновлена)/.test(status || '')) {
            $('asf-steam-password').value = '';
            $('asf-same-account').checked = false;
            $('asf-edit-credentials').setAttribute('aria-expanded', 'false');
            renderAsfCredentialForm();
          }
          asfPendingCommand = '';
          updateAsfButtons();
          const failed = error || /^(Команда не подтверждена|Не удалось|Steam ограничил|Во время запуска ASF записал ошибку|ASF не вернул|Steam ID подключённого бота не совпадает|SAM не подтвердил|Подключение бота не подтверждено|Steam всё ещё отслеживает|Аккаунт занят)/.test(status || '');
          showAsfStatus(error || (status || '').split(' | ').join('\n'), failed ? 'error' : 'normal');
          send('asfAuthStatus');
          break;
        }
        case 'asfBrowse':
          if (d.path) {
            $('asf-executable').value = d.path;
            asfDirty = true;
            asfCanControl = false;
            updateAsfButtons();
            showAsfStatus('Сохраните путь к ASF перед запуском.');
          }
          break;
        case 'libraryBusy':
          $('btn-sync-lib').disabled = Boolean(d.busy);
          break;
        case 'state': {
          const changedAccount = state.shell.dataAccount !== d.dataAccount;
          const changedSteamId = (state.shell.steamId || '') !== (d.steamId || '');
          state.shell = d;
          const favoritesChanged = updateLibraryFavoriteAccount();
          if (changedAccount || changedSteamId) {
            closeLibraryMenu();
            setLibraryItems([]);
            state.libSelecting = false;
            state.libPage = 0;
            state.bulk = null;
            state.chain = {};
            renderLibrary();
            renderBulkQueue();
          } else if (favoritesChanged) renderLibrary();
          if (changedSteamId && !d.isGameMode) {
            farmDashboardSnapshot = null;
            farmObservedAt = null;
            renderFarmDashboard();
            applyAsfAccount(d.steamId || '', '', false);
            updateAsfButtons();
          }
          renderShell();
          if (!d.isGameMode) renderAsfAccount();
          renderFarmToolbar();
          break;
        }
        case 'library':
          if ((d.account || '') !== (state.shell.dataAccount || '')) break;
          setLibraryItems(d.items || []);
          renderLibrary(); renderChain();
          break;
        case 'bulkQueue': renderBulkQueue(d); break;
        case 'achievements': renderAchievements(d); break;
        case 'timeline': applyTimelineDelta(d); break;
        case 'rowStatus': applyRowStatus(d); break;
        case 'chain': state.chain = d; renderChain(); break;
        case 'progress': {
          const pct = d.total > 0 ? (d.current / d.total * 100) : 0;
          if (d.mode === 'chain') {
            $('chain-prog-wrap').hidden = !d.running;
            $('chain-prog-bar').style.width = `${pct.toFixed(1)}%`;
            $('chain-prog-count').textContent = `${d.current} / ${d.total}`;
          } else {
            $('sched-progress-bar').style.width = `${pct.toFixed(1)}%`;
            const rb = $('btn-run-sched');
            rb.classList.toggle('running', Boolean(d.running));
            $('btn-run-sched-label').textContent = d.running ? dict.btnStopSched : dict.btnRunSched;
          }
          break;
        }
        case 'toast': toast(d.kind, d.text); break;
      }
    });
    send('ready');
  }
})();
