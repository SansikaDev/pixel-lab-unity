// Native macOS rumble for Bug Squash.
//
// Unity's Input System can't drive Xbox controller motors on macOS (rumble is Windows-only there), but
// Apple's GameController + CoreHaptics frameworks can. This plugin keeps a looping continuous haptic
// player per motor and only changes intensity, so short Unity pulses are not lost to start-up latency.
// Rising edges also fire a transient "punch" so hits feel immediate.
//
// Built into ../BugSquashHaptics.bundle by build.sh. The "Source~" folder is ignored by Unity.

#import <Foundation/Foundation.h>
#import <GameController/GameController.h>
#import <CoreHaptics/CoreHaptics.h>

static const NSTimeInterval kLoopSeconds = 60.0;
static const float kIdleIntensity = 0.0001f;
static const float kPunchThreshold = 0.08f;

@interface BSHMotor : NSObject
@property (nonatomic, strong) CHHapticEngine *engine;
@property (nonatomic, strong) id<CHHapticAdvancedPatternPlayer> player;
@property (nonatomic, assign) BOOL running;
@property (nonatomic, assign) float lastIntensity;
@end

@implementation BSHMotor

- (instancetype)initWithController:(GCController *)controller locality:(GCHapticsLocality)locality {
    if (!(self = [super init])) return nil;

    NSError *error = nil;
    _engine = [controller.haptics createEngineWithLocality:locality];
    if (_engine == nil) return nil;
    _lastIntensity = 0.0f;

    __weak BSHMotor *weakSelf = self;
    _engine.resetHandler = ^{
        weakSelf.running = NO;
        weakSelf.player = nil;
        weakSelf.lastIntensity = 0.0f;
    };
    _engine.stoppedHandler = ^(CHHapticEngineStoppedReason reason) {
        weakSelf.running = NO;
        weakSelf.player = nil;
        weakSelf.lastIntensity = 0.0f;
    };

    if (![_engine startAndReturnError:&error]) return nil;
    return self;
}

- (BOOL)ensureEngine {
    NSError *error = nil;
    return [self.engine startAndReturnError:&error];
}

- (BOOL)ensurePlayer {
    if (self.player != nil) return YES;
    if (![self ensureEngine]) return NO;

    NSError *error = nil;
    CHHapticEventParameter *full = [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticIntensity value:1.0f];
    CHHapticEvent *event = [[CHHapticEvent alloc] initWithEventType:CHHapticEventTypeHapticContinuous
                                                          parameters:@[full]
                                                        relativeTime:0
                                                            duration:kLoopSeconds];
    CHHapticPattern *pattern = [[CHHapticPattern alloc] initWithEvents:@[event] parameters:@[] error:&error];
    if (pattern == nil) return NO;

    self.player = [self.engine createAdvancedPlayerWithPattern:pattern error:&error];
    if (self.player == nil) return NO;
    self.player.loopEnabled = YES;
    self.player.loopEnd = kLoopSeconds;
    return YES;
}

- (void)firePunch:(float)intensity {
    if (![self ensureEngine]) return;

    NSError *error = nil;
    float punch = MIN(MAX(intensity, 0.35f), 1.0f);
    CHHapticEventParameter *level = [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticIntensity value:punch];
    CHHapticEventParameter *sharpness = [[CHHapticEventParameter alloc] initWithParameterID:CHHapticEventParameterIDHapticSharpness value:0.7f];
    CHHapticEvent *event = [[CHHapticEvent alloc] initWithEventType:CHHapticEventTypeHapticTransient
                                                          parameters:@[level, sharpness]
                                                        relativeTime:0];
    CHHapticPattern *pattern = [[CHHapticPattern alloc] initWithEvents:@[event] parameters:@[] error:&error];
    if (pattern == nil) return;

    id<CHHapticPatternPlayer> punchPlayer = [self.engine createPlayerWithPattern:pattern error:&error];
    [punchPlayer startAtTime:CHHapticTimeImmediate error:&error];
}

- (void)setIntensity:(float)intensity {
    NSError *error = nil;
    float target = intensity <= 0.0f ? 0.0f : MIN(intensity, 1.0f);

    if (target > self.lastIntensity + kPunchThreshold) [self firePunch:target];

    if (![self ensurePlayer]) {
        self.lastIntensity = target;
        return;
    }

    float continuous = target <= 0.0f ? kIdleIntensity : target;
    CHHapticDynamicParameter *level = [[CHHapticDynamicParameter alloc] initWithParameterID:CHHapticDynamicParameterIDHapticIntensityControl
                                                                                      value:continuous
                                                                               relativeTime:0];
    if (!self.running) {
        self.running = [self.player startAtTime:CHHapticTimeImmediate error:&error] && error == nil;
        if (!self.running) {
            self.player = nil;
            self.lastIntensity = target;
            return;
        }
    }

    [self.player sendParameters:@[level] atTime:CHHapticTimeImmediate error:&error];
    self.lastIntensity = target;
}

- (void)shutdown {
    NSError *error = nil;
    if (self.running) [self.player stopAtTime:CHHapticTimeImmediate error:&error];
    self.running = NO;
    self.player = nil;
    self.lastIntensity = 0.0f;
    [self.engine stopWithCompletionHandler:nil];
}

@end

static GCController *sController;
static BSHMotor *sLow;
static BSHMotor *sHigh;
static BOOL sSingleMotor;

static GCController *FindHapticController(void) {
    GCController *current = GCController.current;
    if (current.haptics != nil) return current;
    for (GCController *controller in GCController.controllers) {
        if (controller.haptics != nil) return controller;
    }
    return nil;
}

static void Release(void) {
    [sLow shutdown];
    [sHigh shutdown];
    sLow = nil;
    sHigh = nil;
    sController = nil;
}

static BOOL EnsureMotors(void) {
    GCController *controller = FindHapticController();
    if (controller == nil) {
        Release();
        return NO;
    }
    if (controller == sController && sLow != nil) return YES;

    Release();
    sController = controller;
    NSSet<GCHapticsLocality> *localities = controller.haptics.supportedLocalities;
    sSingleMotor = ![localities containsObject:GCHapticsLocalityLeftHandle] || ![localities containsObject:GCHapticsLocalityRightHandle];
    if (sSingleMotor) {
        sLow = [[BSHMotor alloc] initWithController:controller locality:GCHapticsLocalityDefault];
    } else {
        sLow = [[BSHMotor alloc] initWithController:controller locality:GCHapticsLocalityLeftHandle];
        sHigh = [[BSHMotor alloc] initWithController:controller locality:GCHapticsLocalityRightHandle];
    }
    return sLow != nil;
}

int BSH_Prepare(void) {
    @autoreleasepool {
        @try { return EnsureMotors() ? 1 : 0; }
        @catch (NSException *exception) { return 0; }
    }
}

int BSH_SetMotorSpeeds(float low, float high) {
    @autoreleasepool {
        @try {
            if (!EnsureMotors()) return 0;
            if (sSingleMotor) {
                [sLow setIntensity:MAX(low, high)];
            } else {
                [sLow setIntensity:low];
                [sHigh setIntensity:high];
            }
            return 1;
        }
        @catch (NSException *exception) { return 0; }
    }
}

void BSH_Stop(void) {
    @autoreleasepool {
        @try {
            [sLow setIntensity:0.0f];
            [sHigh setIntensity:0.0f];
        }
        @catch (NSException *exception) {}
    }
}
