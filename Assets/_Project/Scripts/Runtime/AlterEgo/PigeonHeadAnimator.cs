using UnityEngine;

namespace FeverDream.AlterEgo
{
    /// <summary>
    /// Brings the pigeon head to life without a skeleton: every moving part of the model is an object with its pivot at the
    /// joint. The head jerks from pose to pose like a real pigeon's, the eyes get there first, it blinks, talks, breathes,
    /// and tosses its sunglasses back up when they slide too far down the beak. Purely visual.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PigeonHeadAnimator : MonoBehaviour
    {
        private const float HeadStiffness = 520f;
        private const float HeadDamping = 27f;
        private const float CrestStiffness = 260f;
        private const float CrestDamping = 10f;
        private const float BlinkSeconds = 0.16f;
        private const float LidClosedAngle = 60f;

        [Header("Parts (the model faces -Z)")]
        [SerializeField] private Transform neck;
        [SerializeField] private Transform head;
        [SerializeField] private Transform jaw;
        [SerializeField] private Transform eyeLeft;
        [SerializeField] private Transform eyeRight;
        [SerializeField] private Transform lidLeft;
        [SerializeField] private Transform lidRight;
        [SerializeField] private Transform browLeft;
        [SerializeField] private Transform browRight;
        [SerializeField] private Transform glasses;
        [SerializeField] private Transform crest;
        [SerializeField] private Transform[] flames;

        [Header("Behaviour")]
        [Tooltip("Farthest the head turns away from the saucer's nose, in degrees.")]
        [SerializeField, Range(0f, 80f)] private float maxYaw = 55f;
        [SerializeField, Range(0f, 40f)] private float maxPitch = 18f;
        [Tooltip("Seconds between two jerks of the head while silent (min, max).")]
        [SerializeField] private Vector2 glanceSeconds = new Vector2(0.7f, 2.4f);
        [Tooltip("Seconds between two blinks (min, max).")]
        [SerializeField] private Vector2 blinkSeconds = new Vector2(1.8f, 4.5f);
        [Tooltip("Seconds until the glasses have slid down the beak and get tossed back up.")]
        [SerializeField, Min(1f)] private float glassesSlideSeconds = 9f;
        [SerializeField, Range(0f, 40f)] private float jawAngle = 26f;

        private Vector3 neckScale;
        private Vector3 headPosition;
        private Vector3 browLeftPosition;
        private Vector3 browRightPosition;
        private Vector3 glassesPosition;
        private Vector3[] flameScales;

        // Head pose in degrees: x nods down, y turns, z tilts.
        private Vector3 glance;
        private Vector3 pose;
        private Vector3 poseVelocity;
        private float thrust;
        private float thrustVelocity;
        private Vector3 crestPose;
        private Vector3 crestVelocity;
        private float jawOpen;
        private float browLift;
        private float smugLift;
        private float smugLiftTarget;
        private float frown;
        private float lidRest;
        private float glassesSlide;
        private bool tossing;
        private float nextGlanceTime;
        private float nextBlinkTime;
        private float blinkStart = float.NegativeInfinity;
        private float talkUntil;
        private float flinchUntil;
        private Vector3? lookTarget;

        public PigeonMood Mood { get; set; }
        public bool IsTalking => Time.time < talkUntil;

        private void Awake()
        {
            neckScale = neck.localScale;
            headPosition = head.localPosition;
            browLeftPosition = browLeft.localPosition;
            browRightPosition = browRight.localPosition;
            glassesPosition = glasses.localPosition;
            flameScales = System.Array.ConvertAll(flames, flame => flame.localScale);
            nextBlinkTime = Time.time + Random.Range(0.5f, blinkSeconds.y);
        }

        /// <summary>Moves the beak for this long.</summary>
        public void Speak(float seconds)
        {
            talkUntil = Time.time + seconds;
            nextGlanceTime = Time.time;
        }

        /// <summary>World position it faces, or null to face where the saucer points.</summary>
        public void LookAt(Vector3? worldPosition) => lookTarget = worldPosition;

        /// <summary>Turns to the target at once instead of at the next glance.</summary>
        public void GlanceNow() => nextGlanceTime = Time.time;

        /// <summary>Screws its eyes up and throws its head back, for a hit.</summary>
        public void Flinch()
        {
            flinchUntil = Time.time + 0.22f;
            poseVelocity.x -= 260f;
        }

        private void Update()
        {
            // A long frame would make the springs overshoot.
            float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
            if (dt <= 0f)
            {
                return;
            }
            Vector3 aim = AimPose();
            TickGlances(aim);
            TickHead(dt, aim);
            TickEyes(dt, aim);
            TickBeakAndBrows(dt);
            TickGlasses(dt);
            TickFlames();
        }

        /// <summary>Head pose that faces the look target.</summary>
        private Vector3 AimPose()
        {
            if (lookTarget == null)
            {
                return Vector3.zero;
            }
            Vector3 direction = transform.InverseTransformPoint(lookTarget.Value) - transform.InverseTransformPoint(head.position);
            float yaw = Mathf.Atan2(-direction.x, -direction.z) * Mathf.Rad2Deg;
            float down = Mathf.Atan2(-direction.y, new Vector2(direction.x, direction.z).magnitude) * Mathf.Rad2Deg;
            return new Vector3(Mathf.Clamp(down, -maxPitch, maxPitch), Mathf.Clamp(yaw, -maxYaw, maxYaw), 0f);
        }

        private void TickGlances(Vector3 aim)
        {
            if (Mood == PigeonMood.Dizzy)
            {
                float roll = Time.time * 5.5f;
                glance = new Vector3(6f + Mathf.Sin(roll) * 10f, Mathf.Cos(roll) * 16f, Mathf.Sin(roll + 0.8f) * 11f) - aim;
                nextGlanceTime = Time.time;
                return;
            }
            if (Time.time < nextGlanceTime)
            {
                return;
            }

            if (IsTalking)
            {
                glance = new Vector3(Random.Range(-7f, 8f), Random.Range(-9f, 9f), Random.Range(-10f, 10f));
                nextGlanceTime = Time.time + Random.Range(0.22f, 0.6f);
            }
            else if (Mood == PigeonMood.Angry)
            {
                glance = new Vector3(Random.Range(0f, 7f), Random.Range(-4f, 4f), Random.Range(-7f, 7f));
                nextGlanceTime = Time.time + Random.Range(0.35f, 0.9f);
            }
            else
            {
                // Mostly watches its target, now and then something else catches its eye.
                bool distracted = Random.value < 0.3f;
                float side = distracted ? Random.Range(16f, 30f) * (Random.value < 0.5f ? -1f : 1f) : Random.Range(-6f, 6f);
                glance = new Vector3(Random.Range(-5f, 7f), side, Random.Range(-14f, 14f));
                nextGlanceTime = Time.time + Random.Range(glanceSeconds.x, glanceSeconds.y) * (distracted ? 0.6f : 1f);
                smugLiftTarget = Random.value < 0.45f ? 1f : 0f;
            }
            // The head shoots forward with every jerk, as when a pigeon walks.
            thrustVelocity += 0.9f;
        }

        private void TickHead(float dt, Vector3 aim)
        {
            Vector3 target = aim + glance;
            target.y = Mathf.Clamp(target.y, -maxYaw, maxYaw);
            Vector3 acceleration = (target - pose) * HeadStiffness - poseVelocity * HeadDamping;
            poseVelocity += acceleration * dt;
            pose += poseVelocity * dt;
            thrustVelocity += (-thrust * 220f - thrustVelocity * 17f) * dt;
            thrust += thrustVelocity * dt;

            // The neck takes a share of the turn; the head does the rest.
            var neckPose = new Vector3(Mathf.Clamp(pose.x * 0.2f, -4f, 4f), pose.y * 0.3f, Mathf.Clamp(pose.z * 0.25f, -4f, 4f));
            float breath = Mathf.Sin(Time.time * 2.1f) * 0.012f + jawOpen * 0.03f;
            neck.localRotation = Turned(neckPose);
            neck.localScale = Vector3.Scale(neckScale, new Vector3(1f + breath, 1f + breath * 0.5f, 1f + breath));
            head.localRotation = Turned(pose - neckPose);
            head.localPosition = headPosition + Vector3.back * thrust;

            // The tuft lags behind and swings past.
            Vector3 drag = Vector3.ClampMagnitude(poseVelocity * -0.07f, 28f);
            crestVelocity += ((drag - crestPose) * CrestStiffness - crestVelocity * CrestDamping) * dt;
            crestPose += crestVelocity * dt;
            crest.localRotation = Turned(crestPose);
        }

        private void TickEyes(float dt, Vector3 aim)
        {
            // The eyes jump to the new spot at once and settle back as the head catches up.
            Vector3 lead = aim + glance - pose;
            var look = new Vector3(Mathf.Clamp(lead.x, -10f, 10f), Mathf.Clamp(lead.y, -20f, 20f), 0f);
            var lookOther = look;
            if (Mood == PigeonMood.Dizzy)
            {
                float roll = Time.time * 11f;
                look = new Vector3(Mathf.Sin(roll) * 14f, Mathf.Cos(roll) * 18f, 0f);
                lookOther = new Vector3(Mathf.Sin(-roll) * 14f, Mathf.Cos(-roll) * 18f, 0f);
            }
            eyeLeft.localRotation = Quaternion.Slerp(eyeLeft.localRotation, Turned(look), 1f - Mathf.Exp(-40f * dt));
            eyeRight.localRotation = Quaternion.Slerp(eyeRight.localRotation, Turned(lookOther), 1f - Mathf.Exp(-40f * dt));

            if (Time.time >= nextBlinkTime)
            {
                blinkStart = Time.time;
                // Now and then two in a row.
                nextBlinkTime = Time.time + (Random.value < 0.25f ? BlinkSeconds * 1.6f : Random.Range(blinkSeconds.x, blinkSeconds.y));
            }
            float blink = Mathf.Clamp01((Time.time - blinkStart) / BlinkSeconds);
            float closed = Time.time < flinchUntil ? 1f : Mathf.Sin(blink * Mathf.PI);
            float rest = Mood == PigeonMood.Angry ? 6f : IsTalking ? -14f - browLift * 12f : smugLift * -6f;
            lidRest = Mathf.Lerp(lidRest, rest, 1f - Mathf.Exp(-12f * dt));
            float uneven = Mood == PigeonMood.Dizzy ? 20f : 0f;
            lidLeft.localRotation = Turned(new Vector3(Mathf.Lerp(lidRest - uneven, LidClosedAngle, closed), 0f, 0f));
            lidRight.localRotation = Turned(new Vector3(Mathf.Lerp(lidRest + uneven, LidClosedAngle, closed), 0f, 0f));
        }

        private void TickBeakAndBrows(float dt)
        {
            float open = 0f;
            if (IsTalking)
            {
                // Syllables of uneven strength with short pauses between the words.
                float word = Mathf.Clamp01((Mathf.PerlinNoise(Time.time * 2.6f, 3.7f) - 0.28f) * 4f);
                open = Mathf.Abs(Mathf.Sin(Time.time * 15f)) * Mathf.Lerp(0.45f, 1f, Mathf.PerlinNoise(Time.time * 6f, 9.1f)) * word;
            }
            else if (Time.time < flinchUntil)
            {
                open = 0.9f;
            }
            else if (Mood == PigeonMood.Dizzy)
            {
                open = 0.5f + Mathf.Sin(Time.time * 4f) * 0.15f;
            }
            jawOpen = Mathf.Lerp(jawOpen, open, 1f - Mathf.Exp(-30f * dt));
            jaw.localRotation = Turned(new Vector3(jawOpen * jawAngle, 0f, 0f));

            browLift = Mathf.Lerp(browLift, IsTalking ? 0.35f + jawOpen * 0.65f : 0f, 1f - Mathf.Exp(-10f * dt));
            smugLift = Mathf.MoveTowards(smugLift, Mood == PigeonMood.Smug && !IsTalking ? smugLiftTarget : 0f, dt * 6f);
            frown = Mathf.MoveTowards(frown, Mood == PigeonMood.Angry ? 1f : Mood == PigeonMood.Dizzy ? -0.8f : 0f, dt * 5f);
            PlaceBrow(browLeft, browLeftPosition, Mathf.Max(browLift, smugLift), 1f);
            PlaceBrow(browRight, browRightPosition, browLift, -1f);
        }

        private void PlaceBrow(Transform brow, Vector3 rest, float lift, float side)
        {
            // Back as well as up, so the brow follows the round forehead instead of floating off it.
            float height = lift * 0.045f - Mathf.Max(0f, frown) * 0.035f;
            brow.localPosition = rest + new Vector3(0f, height, Mathf.Max(0f, height) * 0.6f);
            brow.localRotation = Quaternion.Euler(0f, 0f, side * (frown * 13f - lift * 5f));
        }

        private void TickGlasses(float dt)
        {
            if (tossing)
            {
                glassesSlide = Mathf.MoveTowards(glassesSlide, 0f, dt * 7f);
                tossing = glassesSlide > 0f;
            }
            else
            {
                glassesSlide += dt / glassesSlideSeconds;
                if (glassesSlide >= 1f)
                {
                    tossing = true;
                    poseVelocity.x -= 330f;
                }
            }
            float slide = glassesSlide * glassesSlide;
            glasses.localPosition = glassesPosition + new Vector3(0f, -0.035f, -0.045f) * slide;
            glasses.localRotation = Turned(new Vector3(slide * 5f + Mathf.Clamp(poseVelocity.x * -0.01f, -3f, 3f), 0f, 0f));
        }

        private void TickFlames()
        {
            float power = Mood == PigeonMood.Dizzy ? (Mathf.PerlinNoise(Time.time * 9f, 0f) > 0.55f ? 0.7f : 0.15f) : Mood == PigeonMood.Angry ? 1.25f : 1f;
            for (int i = 0; i < flames.Length; i++)
            {
                float flicker = Mathf.PerlinNoise(Time.time * 14f, i * 5.3f) - 0.5f;
                flames[i].localScale = Vector3.Scale(flameScales[i], new Vector3(1f - flicker * 0.15f, 1f - flicker * 0.15f, power * (1f + flicker * 0.6f)));
            }
        }

        /// <summary>The model faces -Z, so nodding down is a negative turn around X.</summary>
        private static Quaternion Turned(Vector3 pose) => Quaternion.Euler(-pose.x, pose.y, pose.z);
    }
}
