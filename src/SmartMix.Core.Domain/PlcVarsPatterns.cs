using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Domain;

/// <summary>
/// Единый источник правды для паттернов регистров ПЛК
/// Все адреса регистров определены ЗДЕСЬ - больше никаких magic strings
/// </summary>
public static class PlcVarsPatterns
{
    #region Conf - Конфигурация

    public static class Conf
    {
        public const string BunkerTitle = "BUNKER{0}_TITLE";
        public const string BunkerUseHumidity = "BUNKER{0}_USE_HUMIDITY";
        public const string BunkerHumidity = "BUNKER{0}_HUMIDITY";
        public const string BunkerUsingOfHumidity = "BUNKER{0}_USING_OF_HUMIDITY";
        public const string BunkerUsingOfHumiditySensor = "BUNKER{0}_USING_OF_HUMIDITY_SENSOR";
        public const string BunkerUseManualFore = "BUNKER{0}_USE_MANUAL_ANTICIPATION";
        public const string BunkerManualFore = "BUNKER{0}_FORE";
        public const string BunkerAccuracy = "nciBunker{0}Accuracy";
        public const string BunkerMinDose = "nciBUNKER{0}_MINDOSE";
        public const string BunkerFlowPercent = "BUNKER{0}_ADVANCING_FLOW_PERCENT";
        public const string BunkerTimeLoad = "nciBUNKER{0}_TIME_LOAD";
        public const string BunkerMaxTemp = "nciBunker{0}MaxTemperature";
        public const string BunkerMinTemp = "nciBunker{0}MinTemperature";
        public const string BunkerWeightState = "confBunker{0}WeightState";
        public const string BunkerValveActivePulseMin = "nciBUNKER{0}_VALVE_ACTIVE_PULSE_MIN";

        public const string MixerVolume = "MIXER{0}_VOLUME";
        public const string MixerManualMixTime = "MIXER{0}_MIX_TIME";
        public const string MixerUseManualMixTime = "MIXER{0}_USE_COMMON_MIX_TIME";
        public const string MixerCurLog = "MIXER{0}_CUR_LOG_ENABLED";
        public const string MixerDoserEnabled = "MIXER{0}_DOSER{1}_ON";

        public const string DoserAccuracy = "nciBATCHER{0}_DOSE_ACCURACY";
        public const string DoserMaxWeight = "nciBATCHER{0}_W_MAX";
        public const string DoserMinUnloadTime = "nciBATCHER{0}_UNLOAD_TIME_MIN";
        public const string DoserMaxUnloadTime = "nciBATCHER{0}_UNLOAD_TIME_MAX";
        public const string DoserFilterValue = "nciAI_{0}_f";
        public const string DoserCorrectPercent = "nciBATCHER{0}_PERCENT_CORRECT";
        public const string DoserRelaxTime = "nciBATCHER{0}_TIME_RELAX";
        public const string DoserLoadTime = "nciBATCHER{0}_TIME_LOAD";
        public const string DoserCoefK = "nciAI_{0}_k";
        public const string DoserCoefB = "nciAI_{0}_b";
        public const string DoserStikyMass = "nciBATCHER{0}_W_NALIP";
        public const string DoserFore = "nciPR{0}_FORE";

        public const string ViberUse = "nciUSE_VIBR";
        public const string ViberStartWeight = "nciVIBR{0}_WEIGHT_START";
        public const string ViberWorkTime = "nciVIBR{0}_TIME_WORKING";
        public const string ViberPulseTime = "nciVIBR{0}_TIME_HIGH_PULSE";
        public const string ViberDelayTime = "nciVIBR{0}_TIME_LOW_PULSE";

        public const string ValveTimeToOpenAlarm = "nciVALVE{0}_TIME_TO_ACTIVE";
        public const string ValveTimeToCloseAlarm = "nciVALVE{0}_TIME_TO_DEACTIVE";
        public const string ValveActiveMode = "nciVALVE_ACTIVE_MODE";
        public const string ValveImpulseTime = "nciVALVE{0}_TIME_MAN_ACTIVE";
        public const string ValveTimeWorking = "nciVALVE{0}_TIME_WORKING";

        public const string SkipTopMoveTime = "SKIP{0}_TOP_MOVE_TIME";
        public const string SkipBottomMoveTime = "SKIP{0}_BOTTOM_MOVE_TIME";
        public const string SkipTimeMotionToSensor = "nciSKIP{0}_TIME_MOTION_TO_SENSOR{1}";
        public const string SkipUseBottomSensor = "nciSKIP{0}_USE_BOTTOM_SENSOR";
        public const string SkipMaxWeight = "nciSKIP{0}_MaxWeight";
        public const string SkipUnloadTimeMin = "nciSKIP{0}_UNLOAD_TIME_MIN";
        public const string SkipUnloadLock = "nciSKIP{0}_UNLOAD_LOCK";
        public const string SkipStartBeforeBatchEnd = "nciSkip{0}StartBeforeBatchEndTime";

        public const string AccumulatorUnloadTimeMin = "nciACCUM_UNLOAD_TIME_MIN";
        public const string AccumulatorRelaxTime = "nciACCUM{0}_TIME_RELAX";
        public const string AccumulatorUnloadLock = "nciACCUM{0}_UNLOAD_LOCK";
        public const string AccumulatorUnloadMinTime = "nciACCUM{0}_UNLOAD_TIME_MIN";
        public const string AccumWeightNalip = "nciAccum{0}_WeightNalip";
        public const string AccumUseWeightUnload = "nciAccum{0}_UseWeightUnload";
        public const string AccumMaxTimeUnload = "nciAccum{0}_MaxTimeUnload";

        public const string TransportLineAutoStopTime = "nciLINE{0}_TIME_AUTOSTOP";
        public const string TransportLineAutoStopUse = "nciLINE{0}_AUTOSTOP_USE";
        public const string TransportLineWarmUp = "nciLINE{0}_WARM_UP_TIME";

        public const string SwitchTime = "nciSWITCH_TIME";

        public const string WaterCounterImpulseAmount = "nciWaterCounter{0}ImpulseAmount";
        public const string WaterCounterTimeNoWater = "nciWaterCounter{0}TimeNoWaterAlarm";
        public const string WaterCounterTimeLoseWater = "nciWaterCounter{0}TimeLoseWaterAlarm";
        public const string WaterCounterSetting = "nciWaterCounter{0}MinFLow";

        public const string MixerMaxCurrent = "nciMixer{0}_Max_Current";
        public const string MixerMaxCurrentLoad = "nciMixer{0}_Max_Current_Load";
        public const string MixerCurrentLoadDelay = "nciMixer{0}_Current_Load_Delay";
        public const string MixerEnableCurrentCheck = "nciMixer{0}_EnableCurrentCheck";
        public const string MixerEnableHatchCheck = "nciMixer{0}_EnableHatchCheck";

        public const string CompressorMinPressure = "nciPRESSURE_MIN_VALUE";

        public const string ManualMode = "nciMANUAL";
        public const string HalfAutoMode = "nciHALF_AUTO";
        public const string TrainMode = "nciTRAINER";
        public const string BlockMode = "nciALARM";

        public const string UseBunkerInAccuracyMode = "nciUseBunkerInPreciseDosing";
        public const string UseFixedImpulse = "nciUseFixedImpulse";
        public const string UseTwoStepDosing = "nciTwoStepDosingUse";
        public const string UseBunkerAccuracy = "nciUseAccuracyFromBunker";

        public const string QueryReloadSettings = "nciRequestSettings";
        public const string LimitDateToUpdateRegs = "LimitDateToUpdateRegs";
        public const string TempUserTimeLimit = "TempUserTimeLimit";
        public const string _1CIntegration = "1CIntegrationActive";
        public const string PanelIntegration = "PanelIntegration";
        public const string TelegramIntegration = "TelegramIntegration";
    }

    #endregion

    #region Nci - Network Config Input (настройки, запись)

    public static class Nci
    {
        public const string DoserBatchPhase = "nciBATCHER{0}_BATCH_PHASE";
        public const string DoserStikyMass = "nciBATCHER{0}_W_NALIP";
        public const string DoserMaxWeight = "nciBATCHER{0}_W_MAX";
        public const string DoserMinUnloadTime = "nciBATCHER{0}_UNLOAD_TIME_MIN";
        public const string DoserMaxUnloadTime = "nciBATCHER{0}_UNLOAD_TIME_MAX";
        public const string DoserFilterValue = "nciAI_{0}_f";
        public const string DoserCorrectPercent = "nciBATCHER{0}_PERCENT_CORRECT";
        public const string DoserRelaxTime = "nciBATCHER{0}_TIME_RELAX";
        public const string DoserLoadTime = "nciBATCHER{0}_TIME_LOAD";
        public const string DoserCoefK = "nciAI_{0}_k";
        public const string DoserCoefB = "nciAI_{0}_b";
        public const string DoserAutoSet0 = "nciBATCHER{0}AutoSet0";
        public const string DoserFore = "nciPR{0}_FORE";
        public const string DoserUnloadMode = "nciVALVE_ACTIVE_MODE";
        public const string DoserUnloadSpeed = "nciUnloadSpeedSettings{0}";
        public const string ViberUse = "nciUSE_VIBR";
        public const string ViberStartWeight = "nciVIBR{0}_WEIGHT_START";
        public const string ViberWorkTime = "nciVIBR{0}_TIME_WORKING";
        public const string ViberPulseTime = "nciVIBR{0}_TIME_HIGH_PULSE";
        public const string ViberDelayTime = "nciVIBR{0}_TIME_LOW_PULSE";
        public const string MixerBatchPhase = "nciMIXER{0}_BATCH_PHASE";
        public const string MixerUnloadTime = "nciMIXER{0}_UNLOAD_TIME";
        public const string MixerUnloadExtraTime = "nciMIXER{0}_UNLOAD_EXTRA_TIME";
        public const string MixerUnloadMode = "nciMIXER{0}_UNLOAD_MODE";
        public const string MixerGateNumber = "nciMIXER{0}_GATE_NUMBER";
        public const string MixerGatePulseCount = "nciMixer{0}_Gate{1}_PULSE_COUNT_UNLOAD";
        public const string MixerGatePulseTime = "nciMixer{0}_Gate{1}_Time_Pulse";
        public const string MixerGateDelayTime = "nciMixer{0}_Gate{1}_Time_Delay_Pulse";
        public const string MixerGateDontClose = "nciMixer{0}_Gate{1}_Dont_Close_After_Impulse";
        public const string MixerGateUseFromRecipe = "nciMixer{0}_Gate{1}_UseSettingsFromRecipe";
        public const string MixerGateSensorDelay = "nciMIXER{0}_GATE{1}_SENSOR{2}_TIME_DELAY_TO_ACTIVE";
        public const string MixerTimeToStart = "nciTIME_TO_START_{0}";
        public const string MixerTimeToStop = "nciTIME_TO_STOP_{0}";
        public const string MixerMaxCurrent = "nciMixer{0}_Max_Current";
        public const string MixerMaxCurrentLoad = "nciMixer{0}_Max_Current_Load";
        public const string MixerCurrentLoadDelay = "nciMixer{0}_Current_Load_Delay";
        public const string MixerEnableCurrentCheck = "nciMixer{0}_EnableCurrentCheck";
        public const string MixerEnableHatchCheck = "nciMixer{0}_EnableHatchCheck";
        public const string ValveTimeToOpenAlarm = "nciVALVE{0}_TIME_TO_ACTIVE";
        public const string ValveTimeToCloseAlarm = "nciVALVE{0}_TIME_TO_DEACTIVE";
        public const string ValveImpulseTime = "nciVALVE{0}_TIME_MAN_ACTIVE";
        public const string ValveActiveMode = "nciVALVE_ACTIVE_MODE";
        public const string ValveTimeWorking = "nciVALVE{0}_TIME_WORKING";
        public const string SkipBatchPhase = "nciSKIP{0}_BATCH_PHASE";
        public const string SkipTopMoveTime = "nciSKIP{0}_TOP_MOVE_TIME";
        public const string SkipBottomMoveTime = "nciSKIP{0}_BOTTOM_MOVE_TIME";
        public const string SkipTimeMotionToSensor = "nciSKIP{0}_TIME_MOTION_TO_SENSOR{1}";
        public const string SkipUnloadTimeMin = "nciSKIP{0}_UNLOAD_TIME_MIN";
        public const string SkipUnloadLock = "nciSKIP{0}_UNLOAD_LOCK";
        public const string SkipStartBeforeBatchEnd = "nciSkip{0}StartBeforeBatchEndTime";
        public const string AccumulatorBatchPhase = "nciACCUM{0}_BATCH_PHASE";
        public const string AccumWeightNalip = "nciAccum{0}_WeightNalip";
        public const string AccumUnloadTimeMin = "nciACCUM_UNLOAD_TIME_MIN";
        public const string AccumUnloadLock = "nciACCUM{0}_UNLOAD_LOCK";
        public const string AccumulatorUnloadMinTime = "nciACCUM{0}_UNLOAD_TIME_MIN";
        public const string TransportLineAutoStopTime = "nciLINE{0}_TIME_AUTOSTOP";
        public const string TransportLineAutoStopUse = "nciLINE{0}_AUTOSTOP_USE";
        public const string SwitchTime = "nciSWITCH_TIME";
        public const string BunkerTimeLoad = "nciBUNKER{0}_TIME_LOAD";
        public const string BunkerMinTemp = "nciBunker{0}MinTemperature";
        public const string BunkerMaxTemp = "nciBunker{0}MaxTemperature";
        public const string BunkerMindose = "nciBUNKER{0}_MINDOSE";
        public const string BunkerValveActivePulseMin = "nciBUNKER{0}_VALVE_ACTIVE_PULSE_MIN";
        public const string BunkerUse = "nciBUNKER_USE";
        public const string BunkerMinFore = "nciBUNKER{0}_MIN_FORE";
        public const string Fore = "nciPR{0}_FORE";
        public const string BunkerAutoLoad = "nciBUNKER_MODE_LOAD";
        public const string BunkerAutoHeat = "nciBunkerUseAutoHeat";
        public const string TrailerOff = "nciVALVE_NOT_CORRECT_REACTION";
        public const string ValveUnloadMode = "nciVALVE_ACTIVE_MODE";
        public const string BunkerAccuracy = "nciBunker{0}Accuracy";
        public const string UseBunkerInAccuracyMode = "nciUseBunkerInPreciseDosing";
        public const string UseFixedImpulse = "nciUseFixedImpulse";
        public const string UseTwoStepDosing = "nciTwoStepDosingUse";
        public const string UseBunkerAccuracy = "nciUseAccuracyFromBunker";
        public const string SensorOff = "nciSENSOR_OFF";
        public const string CheckMoisture = "nciMixer{0}_Check_Moisture";
        public const string MixerNormalMoistureInterval = "nciMixer{0}_Normal_Moisture_Interval";
        public const string CorrectionCoef = "nciDWD{0}_Correction_Coef";
        public const string AccumulatorRelaxTime = "nciACCUM{0}_TIME_RELAX";
        public const string AccumulatorUnloadLock = "nciACCUM{0}_UNLOAD_LOCK";
        public const string LineWarmUp = "nciLINE{0}_WARM_UP_TIME";
        public const string MixerMaterialCheckPercent = "nciMaterialCheckPercent";
        public const string EnableBatchCrossing = "nciEnableBatchCrossing";
        public const string QueryReloadSettings = "nciRequestSettings";
        public const string CalibTableX = "nciCalibTableX{0}";
        public const string CalibTableY = "nciCalibTableY{0}";
        public const string SystemTime = "nciTIME_FOR_LICENSE";
        public const string FC_Speed = "nciSpeed_FC_{0}";
        public const string AdvancingFlowPercent = "nciPR{0}_ADVANCING_FLOW_PERCENT";
        public const string UseBottomSensor = "nciSKIP{0}_USE_BOTTOM_SENSOR";
        public const string AutoOffDelay = "nciMIXER{0}_AUTO_OFF_DELAY_TIME";
        public const string AutoOffUsing = "nciMIXER{0}_AUTO_OFF_USING";
        public const string MaxWeightSkip = "nciSKIP{0}_MaxWeight";
        public const string MaxWeightAccum = "nciAccum{0}_MaxWeight";
        public const string BatcherFastDosingPercentage = "nciBATCHER{0}FastDosingPersentage";
        public const string UseWCALGMixer = "nciUse_WC_ALG_M{0}";
        public const string UseMaxMoisture = "nciM{0}UseMaxMoisture";
        public const string FlowmeterMinDose = "nciMixer{0}FlowmeterMinDose";
        public const string WaterDosingOneStep = "nciFlowmeter{0}DosingOneStep";
        public const string WaterDosingAccuracy = "nciFlowmeter{0}Accuracy";
        public const string FlowmeterFore = "nciFlowmeter{0}Fore";
        public const string FlowmeterTimePulse = "nciFlowmeter{0}TimePulse";
        public const string FlowmeterTimeRelax = "nciFlowmeter{0}TimeRelax";
        public const string WaterCounterSetting = "nciWaterCounter{0}MinFLow";
        public const string MixerPause = "nciMIXER{0}_PAUSE";
        public const string TragetSilosNum = "nciTragetSilosNum";
        public const string KubelTimeToOpenValve = "nciKubel{0}TimeToOpenValve";
        public const string KubelTimeToCloseValve = "nciKubel{0}TimeToCloseValve";
        public const string KubelUnloadingTime = "nciKubel{0}UnloadingTime";
        public const string KubelAutoUnload = "nciKubel{0}AutoUnload";
        public const string KubelAutoReturn = "nciKubel{0}AutoReturn";
        public const string KubelMaxMovigTimePassBy = "nciKubel{0}TimeMovingBetweenPost{1}PassBy";
        public const string KubelMaxMovigTimeSlowDown = "nciKubel{0}TimeMovingBetweenPost{1}SlowDown";
        public const string KubelVibrPulseTime = "nciKubel{0}VIBR_TIME_HIGH_PULSE";
        public const string KubelVibrRelaxTime = "nciKubel{0}VIBR_TIME_LOW_PULSE";
        public const string KubelUseVibr = "nciKubel{0}UseVibr";
    }

    #endregion

    #region Nvi - Network Variable Input (команды, запись)

    public static class Nvi
    {
        public const string BATCH_ADD_ANS = "nviBATCH_ADD_ANS";
        public const string ANS_FORE = "nviANS_FORE";
        public const string BATCH_SAVE_REQ = "nviBATCH_SAVE_REQ";
        public const string ResetControlPanel = "nviRESET_CONTROL_PANEL_{0}";
        public const string DoserTimeStartUnload = "nviBATCHER{0}_TIME_START_UNLOAD";
        public const string DoserCalibWeight = "nviAI_{0}_CalibValue";
        public const string BunkerPriority = "nviBUNKER{0}_PR";
        public const string PrioritetWeight = "nviPR{0}_WEIGHT";
        public const string ApplicationNumber = "nviREQ_NUMBER";
        public const string BatchNumber = "nviBATCH_NUMBER";
        public const string ManualCorectWeight = "nviBUNKER{0}_CORRECT_WEIGHT";
        public const string ValveCommandSet = "nviVALVE_ACTIVE_OVD";
        public const string ValveCommand = "nviVALVE_DEACTIVE_OVD";
        public const string MixerMotoHour = "nviMIXER{0}_EN_H";
        public const string UseAutoCorrect = "nviUSE_AUTO_CORRECT";
        public const string VibrationCommand = "nviVIBR_OVD";
        public const string DoserUnloadLock = "nviBATCHER_UNLOAD_LOCK";
        public const string DoserLoadPause = "nciLOAD_PAUSE";
        public const string AccumPause = "nviAccum{0}Pause";
        public const string SkipPause = "nviSkip{0}Pause";
        public const string StartCommand = "nviSTART_CMD";
        public const string StopCommand = "nviSTOP_CMD";
        public const string AlarmReset = "nviALARM_RESET";
        public const string AllowMixerUnload = "nviALLOW_UNLOAD_MIXER{0}";
        public const string FlagOfStatusChangingOfMixer = "nviFLAG_EDIT_BATCH_PHASE_MIXER{0}";
        public const string DoserCalibrationSet0 = "nviAI_Calib_Set0";
        public const string SkipCalibrationSet0 = "nviAccum{0}SetNull";
        public const string DoserCalibrationCommand = "nviAI_Calib_Cmd";
        public const string BunkerHumidityCorrectWeight = "nviBUNKER{0}_HUMIDITY_CORRECT_WEIGHT";
        public const string MixerNumber = "nviMIXER_NUMBER";
        public const string MixerMixTime = "nviMIXER_MIX_TIME";
        public const string WaterCounterTotalAmount = "nviWaterCounter{0}TotalAmount";
        public const string WashExtend = "nviWashExtend";
        public const string WashEnd = "nviWashEnd";
        public const string MixerHudimity = "nviDWD{0}_MoistureSP";
        public const string DoseAmountHalfAuto = "nviDWD{0}_DoseAmountHalfAuto";
        public const string BatchHudimity = "nviBatch_Moisture_SP";
        public const string BatchVolume = "nviBATCH_VOLUME";
        public const string ConfirmBadMoisture = "nviConfirm_Bad_Moisture_{0}";
        public const string DwdStartDose = "nviDWD{0}_Start_Dose";
        public const string DwdStopDose = "nviDWD{0}_Stop_Dose";
        public const string CalibTableCommand = "nviCalibTableCommand{0}";
        public const string NeedReloadNci = "nviFLAG_UPDATE_NCI";
        public const string DoserNeedWash = "nviNeedWash{0}";
        public const string AccumConfirmEmpty = "nviAccum{0}_Confirm_Empty";
        public const string LastBatch = "nviLastBatch";
        public const string QuickReq = "nviQuickReq";
        public const string DO_ST = "nviDO_ST";
        public const string DI_ST = "nviDI_ST";
        public const string ValveMotoHour = "nviVALVE{0}_EN_H";
        public const string VibrMotoHour = "nviVIBR{0}_EN_H";
        public const string StartMotoHour = "nviSTART{0}_EN_H";
        public const string UnloadingPoint = "nviUnloadingPoint";
        public const string MixerUnloadTime = "nviMIXER_UNLOAD_TIME";
        public const string TimeExtraUnload = "nviMixerUnloadExtraTime";
        public const string MixerUnloadMode = "nviMixer_Unload_Mode";
        public const string MixerPulseCountUnload = "nviMixer_Gate_PULSE_COUNT_UNLOAD";
        public const string MixerTimePulse = "nviMixer_Gate_Time_Pulse";
        public const string MixerTimeDelayPulse = "nviMixer_Gate_Time_Delay_Pulse";
        public const string MixerDontCloseAfterImpulse = "nviMixer_Gate_Dont_Close_After_Impulse";
        public const string MixerSenserTimeDelayToActive = "nviMIXER_GATE_SENSOR{0}_TIME_DELAY_TO_ACTIVE";
        public const string TurnerTargetBunker = "nviTurnerTargetBunker";
        public const string ResetPlc = "nviResetPLC";
        public const string BatchMoistureCoef = "nviBatch_Moisture_Coef";
        public const string Batch_Moisture_SP = "nviBatch_Moisture_SP";
        public const string CalibCurrentRecipe = "nviCalibCurrentRecipe";
        public const string CalibratedRecipeVolumeSelect = "nviCalibVolumeSelector";
        public const string BatchWaterUncorrected = "nviBatchWaterUncorrected";
        public const string Batch_Moisture_Steep = "nviBatch_Moisture_Steep";
        public const string Batch_Moisture_Ofset = "nviBatch_Moisture_Ofset";
        public const string StatrDrying = "nviStartDrying";
        public const string StopDrying = "nviStopDrying";
        public const string ResetDrying = "nviResetDryingAlg";
        public const string KubelModeAuto = "nviKubel{0}ModeAuto";
        public const string TargetPost = "nviKubel{0}TargetPost";
        public const string KubelGateOpen = "nviKubel{0}Gate1OpenCMD";
        public const string KubelGateClose = "nviKubel{0}Gate1CloseCMD";
        public const string KubelForward = "nviKubel{0}ForwardCMD";
        public const string KubelBackward = "nviKubel{0}BackwardCMD";
        public const string KubelResetMoving = "nviKubel{0}ResetMovingCMD";
        public const string KubelLock = "nviKubel{0}Lock";
        public const string KubelResetAlg = "nviKubel{0}ResetAlgCMD";
        public const string KubelResetAlarms = "nviKubel{0}ResetAlarms";
        public const string KubelVibrCMD = "nviKubel{0}VibrCMD";
        public const string KubelOperUnloadCMD = "nviKubel{0}OperUnloadCMD";
        public const string RetentionWash = "nviHoldMaterial_{0}";
        public const string BunkerTargetWeight = "nviBUNKER{0}_TARGET_WEIGHT";
        public const string StartDosing = "nviBUNKER{0}_START_DOSING";
        public const string BunkerCalibWeight = "nviBUNKER{0}_CALIB_WEIGHT";
        public const string BunkerCalibCommand = "nviBUNKER{0}_CALIB_CMD";
        public const string BunkerNeedWash = "nviBUNKER{0}_NEED_WASH";
    }

    #endregion

    #region Nvo - Network Variable Output (состояния, чтение)

    public static class Nvo
    {
        public const string REQ_FORE = "nvoREQ_FORE";
        public const string BATCH_SAVE_ANS = "nvoBATCH_SAVE_ANS";
        public const string BATCH_ADD_REQ = "nvoBATCH_ADD_REQ";
        public const string BATCH_SAVE_COUNT = "nvoBATCH_SAVE_COUNT";
        public const string PR_FORE = "nvoPR_FORE";
        public const string NUMBER_BATCHER_FORE = "nvoNUMBER_BATCHER_FORE";
        public const string WEIGHT_FORE = "nvoWEIGHT_FORE";
        public const string MixerReadyToUnload = "nvoMixer{0}_Ready_To_Unload";
        public const string DoserApplication = "nvoBATCHER{0}_REQ_POINT";
        public const string DoserLastBatch = "nvoBATCHER{0}_LAST_BATCH";
        public const string DoserBatch = "nvoBATCHER{0}_BATCH_POINT";
        public const string AccumulatorApplication = "nvoACCUM{0}_REQ_POINT";
        public const string AccumulatorBatch = "nvoACCUM{0}_BATCH_POINT";
        public const string AccumulatorLastBatch = "nvoACCUM{0}_LAST_BATCH";
        public const string AccumulatorTimeToUnloadStart = "nvoACCUM{0}_REMAIN_TIME_START_UNLOAD";
        public const string AccumulatorUnloadTime = "nvoACCUM{0}_REMAIN_TIME_UNLOAD";
        public const string AccumulatorBunkerWeight = "nvoACCUM{0}_BUNKER{1}_WEIGHT";
        public const string BunkerAutoCounter = "nvoCOUNT_AUTO_{0}";
        public const string BunkerManualCounter = "nvoCOUNT_MANUAL_{0}";
        public const string SaveMoistureCoef = "nvoSAVE_MOISTURE_COEF_M{0}";
        public const string BunkerAutoCounterSave = "nvoSAVE_COUNT_AUTO_{0}";
        public const string BunkerManualCounterSave = "nvoSAVE_COUNT_MANUAL_{0}";
        public const string BunkerCorrectCounter = "nvoBUNKER{0}_CORRECT_WEIGHT";
        public const string BunkerCorrectCounterSave = "nvoSAVE_BUNKER{0}_CORRECT_WEIGHT";
        public const string BunkerNeedWeight = "nvoBUNKER{0}_NEED_WEIGHT";
        public const string BunkerPriority = "nvoBUNKER{0}_PR";
        public const string PlcReady = "nvoPLC_READY";
        public const string ApplicationNumber = "nvoREQ_NUMBER";
        public const string BatchNumber = "nvoBATCH_NUMBER";
        public const string MixerNumber = "nvoMIXER_NUMBER";
        public const string MixerDisplayStatus = "nvoMIXER{0}_DISPLAY_ST";
        public const string ValveCommandStatus = "nvoVALVE_CMD";
        public const string SensorStatus = "nvoSENSOR_ST";
        public const string DoserWaitTime = "nvoBATCHER{0}_REMAIN_TIME_START_UNLOAD";
        public const string MixerMotoHour = "nvoMIXER{0}_EN_H";
        public const string CompressorMotoHour = "nvoSTART{0}_EN_H";
        public const string MixerApplicationNumber = "nvoMIXER{0}_REQ_POINT";
        public const string MixerBatchNumber = "nvoMIXER{0}_BATCH_POINT";
        public const string MixerLastBatch = "nvoMIXER{0}_LAST_BATCH";
        public const string MixerBunkerWeight = "nvoMIXER{0}_BUNKER{1}_WEIGHT";
        public const string MixerBunkerNeedWeight = "nvoMIXER{0}_BUNKER{1}_NEED_WEIGHT";
        public const string MixerMixTime = "nvoMIXER{0}_REMAIN_TIME_MIX";
        public const string MixerUnloadTime = "nvoMIXER{0}_REMAIN_TIME_UNLOAD";
        public const string CurrentConvert = "nvoCUR{0}_CONVERT";
        public const string CurrentNotConvert = "nvoCUR{0}";
        public const string StartCommand = "nvoSTART_CMD";
        public const string StartStatus = "nvoSTART_ST";
        public const string MixerRemainTimeToStart = "nvoMIXER{0}_REMAIN_TIME_START";
        public const string VibrationCommand = "nvoVIBR_CMD";
        public const string GlobalValveStatus = "nvoVALVE_ST";
        public const string PlcBatchNumber = "nvoBATCH_NUMBER_{0}";
        public const string PlcBatchStatus = "nvoBATCH_ST_{0}";
        public const string PlcApplicationNumber = "nvoREQ_NUMBER_{0}";
        public const string SkipRemainTimeStartUnload = "nvoSKIP{0}_REMAIN_TIME_START_UNLOAD";
        public const string SkipRemainTimeUnload = "nvoSKIP{0}_REMAIN_TIME_UNLOAD";
        public const string SkipBunkerWeight = "nvoSKIP{0}_BUNKER{1}_WEIGHT";
        public const string SkipApplication = "nvoSKIP{0}_REQ_POINT";
        public const string SkipBatch = "nvoSKIP{0}_BATCH_POINT";
        public const string SkipLastBatch = "nvoSKIP{0}_LAST_BATCH";
        public const string AccumulatorCurrentWeight = "nvoACCUM{0}_CURRENT_WEIGHT";
        public const string AccumulatorRemainingStartUnloadTime = "nvoACCUM{0}_REMAIN_TIME_START_UNLOAD";
        public const string AccumulatorRemainingUnloadTime = "nvoACCUM{0}_REMAIN_TIME_UNLOAD";
        public const string DoserCurrentWeight = "nvoBATCHER{0}_CURRENT_WEIGHT";
        public const string DoserTargetWeight = "nvoBATCHER{0}_TARGET_WEIGHT";
        public const string DoserErrorCode = "nvoBATCHER{0}_ERROR_CODE";
        public const string MixerCurrentVolume = "nvoMIXER{0}_CURRENT_VOLUME";
        public const string MixerCurrentWeight = "nvoMIXER{0}_CURRENT_WEIGHT";
        public const string MixerMoisture = "nvoMIXER{0}_MOISTURE";
        public const string MixerRecipeNumber = "nvoMIXER{0}_RECIPE_NUMBER";
        public const string MixerBatchSequenceNumber = "nvoMIXER{0}_BATCH_NUMBER";
        public const string MixerActiveApplicationNumber = "nvoMIXER{0}_APPLICATION_NUMBER";
        public const string MixerRemainingMixTime = "nvoMIXER{0}_REMAIN_TIME_MIX";
        public const string MixerRemainingUnloadTime = "nvoMIXER{0}_REMAIN_TIME_UNLOAD";
        public const string MixerRemainingStartTime = "nvoMIXER{0}_REMAIN_TIME_START";
        public const string MixerIsPaused = "nvoMIXER{0}_IS_PAUSED";
        public const string MixerMotorCurrent = "nvoMIXER{0}_MOTOR_CURRENT";
        public const string MixerMotoHours = "nvoMIXER{0}_MOTO_HOURS";
        public const string MixerErrorCode = "nvoMIXER{0}_ERROR_CODE";
        public const string MixerGateStatus = "nvoMIXER{0}_GATE{1}_STATUS";
        public const string SkipCurrentWeight = "nvoSKIP{0}_CURRENT_WEIGHT";
        public const string SkipCurrentBunker = "nvoSKIP{0}_CURRENT_BUNKER";
        public const string SkipApplicationNumber = "nvoSKIP{0}_APPLICATION_NUMBER";
        public const string SkipBatchNumber = "nvoSKIP{0}_BATCH_NUMBER";
        public const string SkipRemainingStartUnloadTime = "nvoSKIP{0}_REMAIN_TIME_START_UNLOAD";
        public const string SkipRemainingUnloadTime = "nvoSKIP{0}_REMAIN_TIME_UNLOAD";
        public const string SkipIsPaused = "nvoSKIP{0}_IS_PAUSED";
        public const string SkipErrorCode = "nvoSKIP{0}_ERROR_CODE";
        public const string SkipMotoHours = "nvoSKIP{0}_MOTO_HOURS";
        public const string AccumulatorApplicationNumber = "nvoACCUM{0}_APPLICATION_NUMBER";
        public const string AccumulatorBatchNumber = "nvoACCUM{0}_BATCH_NUMBER";
        public const string AccumulatorIsPaused = "nvoACCUM{0}_IS_PAUSED";
        public const string AccumulatorErrorCode = "nvoACCUM{0}_ERROR_CODE";
        public const string AccumulatorMotoHours = "nvoACCUM{0}_MOTO_HOURS";
        public const string BunkerCurrentWeight = "nvoBUNKER{0}_CURRENT_WEIGHT";
        public const string BunkerCurrentMaterial = "nvoBUNKER{0}_CURRENT_MATERIAL";
        public const string BunkerAlarm = "nvoBUNKER{0}_ALARM";
        public const string BunkerAutoCount = "nvoCOUNT_AUTO_{0}";
        public const string BunkerManualCount = "nvoCOUNT_MANUAL_{0}";
        public const string BunkerCorrectWeight = "nvoBUNKER{0}_CORRECT_WEIGHT";
        public const string BunkerHighLevel = "nvoBUNKER{0}_HIGH_LEVEL";
        public const string BunkerLowLevel = "nvoBUNKER{0}_LOW_LEVEL";
        public const string BunkerFilterActive = "nvoBUNKER{0}_FILTER_ACTIVE";
        public const string ViberIsWorking = "nvoVIBR{0}_IS_WORKING";
        public const string ViberCurrentMode = "nvoVIBR{0}_CURRENT_MODE";
        public const string ViberMotoHours = "nvoVIBR{0}_MOTO_HOURS";
        public const string ViberErrorCode = "nvoVIBR{0}_ERROR_CODE";
        public const string ValveIsOpen = "nvoVALVE{0}_IS_OPEN";
        public const string ValveAlarm = "nvoVALVE{0}_ALARM";
        public const string ValveStatus = "nvoVALVE{0}_STATUS";
        public const string ValveMotoHours = "nvoVALVE{0}_MOTO_HOURS";
        public const string ValveErrorCode = "nvoVALVE{0}_ERROR_CODE";
        public const string ValveOpenDuration = "nvoVALVE{0}_OPEN_DURATION";
        public const string TransportLineIsRunning = "nvoTRANSPORT_LINE{0}_IS_RUNNING";
        public const string TransportLineMotoHours = "nvoTRANSPORT_LINE{0}_MOTO_HOURS";
        public const string TransportLineErrorCode = "nvoTRANSPORT_LINE{0}_ERROR_CODE";
        public const string TransportLineRunningTime = "nvoTRANSPORT_LINE{0}_RUNNING_TIME";
        public const string CompressorIsRunning = "nvoCOMPRESSOR{0}_IS_RUNNING";
        public const string CompressorLowPressure = "nvoCOMPRESSOR{0}_LOW_PRESSURE";
        public const string CompressorPressure = "nvoCOMPRESSOR{0}_PRESSURE";
        public const string CompressorMotoHours = "nvoCOMPRESSOR{0}_MOTO_HOURS";
        public const string CompressorErrorCode = "nvoCOMPRESSOR{0}_ERROR_CODE";
        public const string SwitchPosition = "nvoSWITCH{0}_POSITION";
        public const string SwitchIsMoving = "nvoSWITCH{0}_IS_MOVING";
        public const string SwitchMotoHours = "nvoSWITCH{0}_MOTO_HOURS";
        public const string SwitchErrorCode = "nvoSWITCH{0}_ERROR_CODE";
        public const string KubelMode = "nvoKUBEL{0}_MODE";
        public const string KubelCurrentPost = "nvoKUBEL{0}_CURRENT_POST";
        public const string KubelIsMoving = "nvoKUBEL{0}_IS_MOVING";
        public const string KubelGateOpen = "nvoKUBEL{0}_GATE_OPEN";
        public const string KubelViberActive = "nvoKUBEL{0}_VIBR_ACTIVE";
        public const string KubelMotoHours = "nvoKUBEL{0}_MOTO_HOURS";
        public const string KubelErrorCode = "nvoKUBEL{0}_ERROR_CODE";
        public const string KubelIsLocked = "nvoKUBEL{0}_IS_LOCKED";
        public const string SensorMoisture = "nvoSENSOR{0}_MOISTURE";
        public const string SensorTemperature = "nvoSENSOR{0}_TEMPERATURE";
        public const string SensorWeight = "nvoSENSOR{0}_WEIGHT";
        public const string SensorRawValue = "nvoSENSOR{0}_RAW_VALUE";
        public const string SensorIsCalibrated = "nvoSENSOR{0}_IS_CALIBRATED";
        public const string SensorErrorCode = "nvoSENSOR{0}_ERROR_CODE";
        public const string BunkerConsumptionWeight = "nvoBUNKER{0}_CONSUMPTION_WEIGHT";
    }

    #endregion

    #region Alm - Аварии

    public static class Alm
    {
        public const string Doser = "almBATCHER{0}";
        public const string Accumulator = "almACCUM{0}";
        public const string Mixer = "almMIXER{0}";
        public const string ValveNotOpen = "almValveNotActive";
        public const string ValveNotClose = "almValveNotDeactive";
        public const string SwitchsNotCorrectState = "almSWITCH_NOT_CORRECT";
        public const string ComponentMoreMaxValue = "almMixer{0}ComponentMoreMaxValue";
        public const string ComponentLessMinValue = "almMixer{0}ComponentLessMinValue";
        public const string SwitchImNotCorrectState = "almSWITCH_IM_NOT_CORRECT_STATE";
        public const string SwitchWaterNotCorrectState = "almSWITCH_WATER_NOT_CORRECT_STATE";
        public const string SwitchCementNotCorrectState = "almSWITCH_CEM_NOT_CORRECT_STATE";
        public const string SwitchConcreteNotCorrectState = "almSWITCH_CONCRETE_NOT_CORRECT_STATE";
        public const string LowPressure = "almLOW_PRESSURE";
        public const string BunkerTimeLoad = "almTIME_LOAD_BUNKER";
        public const string Skip = "almSKIP{0}";
        public const string WaterCounterNoWater = "almWaterCounter{0}NoWater";
        public const string WaterCounterLoseWater = "almWaterCounter{0}LoseWater";
        public const string WaterCounterTimeIsOver = "nvoDWD{0}_TimeIsOver";
        public const string TransportLine = "almLINE{0}";
    }

    #endregion

    #region Free - Свободные регистры

    public static class Free
    {
        public const string BunkerWeightState = "confBunker{0}WeightState";
    }

    #endregion

    #region Helper extensions для удобного использования

    public static string DoserCurrentWeight(this int number) => string.Format(Nvo.DoserCurrentWeight, number);
    public static string DoserTargetWeight(this int number) => string.Format(Nvo.DoserTargetWeight, number);
    public static string DoserBatchPhase(this int number) => string.Format(Nci.DoserBatchPhase, number);
    public static string MixerBatchPhase(this int number) => string.Format(Nci.MixerBatchPhase, number);
    public static string MixerCurrentVolume(this int number) => string.Format(Nvo.MixerCurrentVolume, number);
    public static string MixerCurrentWeight(this int number) => string.Format(Nvo.MixerCurrentWeight, number);
    public static string MixerMoisture(this int number) => string.Format(Nvo.MixerMoisture, number);
    public static string MixerRecipeNumber(this int number) => string.Format(Nvo.MixerRecipeNumber, number);
    public static string MixerBatchNumber(this int number) => string.Format(Nvo.MixerBatchNumber, number);
    public static string MixerApplicationNumber(this int number) => string.Format(Nvo.MixerApplicationNumber, number);
    public static string MixerRemainingMixTime(this int number) => string.Format(Nvo.MixerRemainingMixTime, number);
    public static string MixerRemainingUnloadTime(this int number) => string.Format(Nvo.MixerRemainingUnloadTime, number);
    public static string MixerRemainingStartTime(this int number) => string.Format(Nvo.MixerRemainingStartTime, number);
    public static string MixerIsPaused(this int number) => string.Format(Nvo.MixerIsPaused, number);
    public static string MixerMotorCurrent(this int number) => string.Format(Nvo.MixerMotorCurrent, number);
    public static string MixerMotoHours(this int number) => string.Format(Nvo.MixerMotoHours, number);
    public static string MixerErrorCode(this int number) => string.Format(Nvo.MixerErrorCode, number);
    public static string MixerGateStatus(this int number, int gate) => string.Format(Nvo.MixerGateStatus, number, gate);
    public static string SkipBatchPhase(this int number) => string.Format(Nci.SkipBatchPhase, number);
    public static string SkipCurrentWeight(this int number) => string.Format(Nvo.SkipCurrentWeight, number);
    public static string SkipBunkerWeight(this int number, int bunker) => string.Format(Nvo.SkipBunkerWeight, number, bunker);
    public static string SkipCurrentBunker(this int number) => string.Format(Nvo.SkipCurrentBunker, number);
    public static string SkipApplicationNumber(this int number) => string.Format(Nvo.SkipApplicationNumber, number);
    public static string SkipBatchNumber(this int number) => string.Format(Nvo.SkipBatchNumber, number);
    public static string SkipRemainingStartUnloadTime(this int number) => string.Format(Nvo.SkipRemainingStartUnloadTime, number);
    public static string SkipRemainingUnloadTime(this int number) => string.Format(Nvo.SkipRemainingUnloadTime, number);
    public static string SkipIsPaused(this int number) => string.Format(Nvo.SkipIsPaused, number);
    public static string SkipErrorCode(this int number) => string.Format(Nvo.SkipErrorCode, number);
    public static string SkipMotoHours(this int number) => string.Format(Nvo.SkipMotoHours, number);
    public static string AccumulatorBatchPhase(this int number) => string.Format(Nci.AccumulatorBatchPhase, number);
    public static string AccumulatorCurrentWeight(this int number) => string.Format(Nvo.AccumulatorCurrentWeight, number);
    public static string AccumulatorRemainingStartUnloadTime(this int number) => string.Format(Nvo.AccumulatorRemainingStartUnloadTime, number);
    public static string AccumulatorRemainingUnloadTime(this int number) => string.Format(Nvo.AccumulatorRemainingUnloadTime, number);
    public static string AccumulatorApplicationNumber(this int number) => string.Format(Nvo.AccumulatorApplicationNumber, number);
    public static string AccumulatorBatchNumber(this int number) => string.Format(Nvo.AccumulatorBatchNumber, number);
    public static string AccumulatorIsPaused(this int number) => string.Format(Nvo.AccumulatorIsPaused, number);
    public static string AccumulatorErrorCode(this int number) => string.Format(Nvo.AccumulatorErrorCode, number);
    public static string AccumulatorMotoHours(this int number) => string.Format(Nvo.AccumulatorMotoHours, number);
    public static string BunkerCurrentWeight(this int number) => string.Format(Nvo.BunkerCurrentWeight, number);
    public static string BunkerCurrentMaterial(this int number) => string.Format(Nvo.BunkerCurrentMaterial, number);
    public static string BunkerAlarm(this int number) => string.Format(Nvo.BunkerAlarm, number);
    public static string BunkerConsumptionWeight(this int number) => string.Format(Nvo.BunkerConsumptionWeight, number);
    public static string BunkerAutoCount(this int number) => string.Format(Nvo.BunkerAutoCount, number);
    public static string BunkerManualCount(this int number) => string.Format(Nvo.BunkerManualCount, number);
    public static string BunkerCorrectWeight(this int number) => string.Format(Nvo.BunkerCorrectWeight, number);
    public static string BunkerNeedWeight(this int number) => string.Format(Nvo.BunkerNeedWeight, number);
    public static string BunkerPriority(this int number) => string.Format(Nvo.BunkerPriority, number);
    public static string BunkerHighLevel(this int number) => string.Format(Nvo.BunkerHighLevel, number);
    public static string BunkerLowLevel(this int number) => string.Format(Nvo.BunkerLowLevel, number);
    public static string BunkerFilterActive(this int number) => string.Format(Nvo.BunkerFilterActive, number);
    public static string BunkerUse(this int number) => string.Format(Nci.BunkerUse, number);
    public static string AccumWeightNalip(this int number) => string.Format(Nci.AccumWeightNalip, number);
    public static string CompressorErrorCode(this int number) => string.Format(Nvo.CompressorErrorCode, number);
    public static string CompressorIsRunning(this int number) => string.Format(Nvo.CompressorIsRunning, number);
    public static string CompressorLowPressure(this int number) => string.Format(Nvo.CompressorLowPressure, number);
    public static string CompressorMotoHours(this int number) => string.Format(Nvo.CompressorMotoHours, number);
    public static string CompressorPressure(this int number) => string.Format(Nvo.CompressorPressure, number);
    public static string DoserErrorCode(this int number) => string.Format(Nvo.DoserErrorCode, number);
    public static string DoserNeedWash(this int number) => string.Format(Nvi.DoserNeedWash, number);
    public static string DoserStikyMass(this int number) => string.Format(Nci.DoserStikyMass, number);
    public static string KubelCurrentPost(this int number) => string.Format(Nvo.KubelCurrentPost, number);
    public static string KubelErrorCode(this int number) => string.Format(Nvo.KubelErrorCode, number);
    public static string KubelGateOpen(this int number) => string.Format(Nvo.KubelGateOpen, number);
    public static string KubelIsLocked(this int number) => string.Format(Nvo.KubelIsLocked, number);
    public static string KubelIsMoving(this int number) => string.Format(Nvo.KubelIsMoving, number);
    public static string KubelMode(this int number) => string.Format(Nvo.KubelMode, number);
    public static string KubelMotoHours(this int number) => string.Format(Nvo.KubelMotoHours, number);
    public static string KubelTargetPost(this int number) => string.Format(Nvi.TargetPost, number);
    public static string KubelViberActive(this int number) => string.Format(Nvo.KubelViberActive, number);
    public static string MixerGateDelayTime(this int mixerNumber, int gateNumber) => string.Format(Nci.MixerGateDelayTime, mixerNumber, gateNumber);
    public static string MixerGateDontCloseAfterImpulse(this int mixerNumber, int gateNumber) => string.Format(Nci.MixerGateDontClose, mixerNumber, gateNumber);
    public static string MixerGatePulseCount(this int mixerNumber, int gateNumber) => string.Format(Nci.MixerGatePulseCount, mixerNumber, gateNumber);
    public static string MixerGatePulseTime(this int mixerNumber, int gateNumber) => string.Format(Nci.MixerGatePulseTime, mixerNumber, gateNumber);
    public static string MixerGateSensorDelay(this int mixerNumber, int gateNumber, int sensorNumber = 1) => string.Format(Nci.MixerGateSensorDelay, mixerNumber, gateNumber, sensorNumber);
    public static string MixerGateUseFromRecipe(this int mixerNumber, int gateNumber) => string.Format(Nci.MixerGateUseFromRecipe, mixerNumber, gateNumber);
    public static string SensorErrorCode(this int number) => string.Format(Nvo.SensorErrorCode, number);
    public static string SensorIsCalibrated(this int number) => string.Format(Nvo.SensorIsCalibrated, number);
    public static string SensorMoisture(this int number) => string.Format(Nvo.SensorMoisture, number);
    public static string SensorRawValue(this int number) => string.Format(Nvo.SensorRawValue, number);
    public static string SensorTemperature(this int number) => string.Format(Nvo.SensorTemperature, number);
    public static string SensorWeight(this int number) => string.Format(Nvo.SensorWeight, number);
    public static string SwitchErrorCode(this int number) => string.Format(Nvo.SwitchErrorCode, number);
    public static string SwitchIsMoving(this int number) => string.Format(Nvo.SwitchIsMoving, number);
    public static string SwitchMotoHours(this int number) => string.Format(Nvo.SwitchMotoHours, number);
    public static string SwitchPosition(this int number) => string.Format(Nvo.SwitchPosition, number);
    public static string TransportLineErrorCode(this int number) => string.Format(Nvo.TransportLineErrorCode, number);
    public static string TransportLineIsRunning(this int number) => string.Format(Nvo.TransportLineIsRunning, number);
    public static string TransportLineMotoHours(this int number) => string.Format(Nvo.TransportLineMotoHours, number);
    public static string TransportLineRunningTime(this int number) => string.Format(Nvo.TransportLineRunningTime, number);
    public static string ValveAlarm(this int number) => string.Format(Nvo.ValveAlarm, number);
    public static string ValveErrorCode(this int number) => string.Format(Nvo.ValveErrorCode, number);
    public static string ValveIsOpen(this int number) => string.Format(Nvo.ValveIsOpen, number);
    public static string ValveMotoHours(this int number) => string.Format(Nvo.ValveMotoHours, number);
    public static string ValveOpenDuration(this int number) => string.Format(Nvo.ValveOpenDuration, number);
    public static string ValveStatus(this int number) => string.Format(Nvo.ValveStatus, number);
    public static string ViberCurrentMode(this int number) => string.Format(Nvo.ViberCurrentMode, number);
    public static string ViberErrorCode(this int number) => string.Format(Nvo.ViberErrorCode, number);
    public static string ViberIsWorking(this int number) => string.Format(Nvo.ViberIsWorking, number);
    public static string ViberMotoHours(this int number) => string.Format(Nvo.ViberMotoHours, number);
}

#endregion
