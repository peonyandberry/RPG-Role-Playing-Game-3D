using Godot;
using System;

namespace RPG3D.Autoloads
{
    /// <summary>
    /// Pengurus audio dengan kesan bunyi prosedural (zero-asset).
    /// Semua SFX disintesis semasa runtime sebagai AudioStreamWav 16-bit PCM mono 22050 Hz,
    /// jadi projek tidak memerlukan sebarang fail .wav/.ogg luaran.
    /// </summary>
    public partial class AudioManager : Node
    {
        public static AudioManager Instance { get; private set; }

        private const int SampleRate = 22050;

        public override void _EnterTree()
        {
            if (Instance != null && Instance != this)
            {
                QueueFree();
                return;
            }
            Instance = this;

            // Pastikan bunyi tetap berbunyi walaupun permainan di-pause
            ProcessMode = ProcessModeEnum.Always;
        }

        public override void _Ready()
        {
            EventBus.Instance.PlayerLeveledUp += OnPlayerLeveledUp;
            EventBus.Instance.DialogueLineUpdated += OnDialogueLineUpdated;
            EventBus.Instance.QuestAccepted += OnQuestAccepted;
            EventBus.Instance.QuestCompleted += OnQuestCompleted;
        }

        public override void _ExitTree()
        {
            EventBus.Instance.PlayerLeveledUp -= OnPlayerLeveledUp;
            EventBus.Instance.DialogueLineUpdated -= OnDialogueLineUpdated;
            EventBus.Instance.QuestAccepted -= OnQuestAccepted;
            EventBus.Instance.QuestCompleted -= OnQuestCompleted;
        }

        // --- KESAN BUNYI UMUM (PUBLIC SFX API) ---

        /// <summary>Sentapan pedang: sapuan white-noise menurun (~0.14s).</summary>
        public void PlaySwordSwing()
        {
            int length = (int)(0.14f * SampleRate);
            float[] samples = new float[length];
            var rng = new Random();

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                // Amplitud menurun dengan frekuensi "whoosh" yang menurun
                float envelope = Mathf.Sin(Mathf.Pi * t) * (1.0f - t);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float filtered = noise * Mathf.Lerp(1.0f, 0.15f, t);
                samples[i] = filtered * envelope * 0.6f;
            }

            PlayBuffer(samples);
        }

        /// <summary>Timpakan serangan: hentuman rendah + crunch (~0.15s).</summary>
        public void PlayHitImpact()
        {
            int length = (int)(0.15f * SampleRate);
            float[] samples = new float[length];
            var rng = new Random();

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                float envelope = Mathf.Pow(1.0f - t, 2.5f);

                // Hentuman rendah (sine menurun pantas)
                float thudFreq = Mathf.Lerp(160.0f, 45.0f, t * 3.0f);
                float thud = Mathf.Sin(Mathf.Tau * thudFreq * i / SampleRate) * 0.8f;

                // Crunch (noise pendek di awal)
                float crunch = (t < 0.25f) ? (float)(rng.NextDouble() * 2.0 - 1.0) * 0.5f : 0.0f;

                samples[i] = (thud + crunch) * envelope * 0.7f;
            }

            PlayBuffer(samples);
        }

        /// <summary>Naik tahap: arpeggio major cerah C5 -> E5 -> G5 -> C6 (~0.55s).</summary>
        public void PlayLevelUp()
        {
            float[] noteFreqs = { 523.25f, 659.25f, 783.99f, 1046.50f }; // C5, E5, G5, C6
            float noteDuration = 0.55f / noteFreqs.Length;
            int noteLength = (int)(noteDuration * SampleRate);
            int totalLength = (int)(0.55f * SampleRate);
            float[] samples = new float[totalLength];

            for (int n = 0; n < noteFreqs.Length; n++)
            {
                int offset = n * noteLength;
                for (int i = 0; i < noteLength && offset + i < totalLength; i++)
                {
                    float t = (float)i / noteLength;
                    float envelope = Mathf.Sin(Mathf.Pi * t);
                    float sine = Mathf.Sin(Mathf.Tau * noteFreqs[n] * i / SampleRate);
                    float harmonic = Mathf.Sin(Mathf.Tau * noteFreqs[n] * 2.0f * i / SampleRate) * 0.25f;
                    samples[offset + i] += (sine + harmonic) * envelope * 0.35f;
                }
            }

            PlayBuffer(samples);
        }

        /// <summary>Penyembuhan: gelombang sine menaik lembut (~0.3s).</summary>
        public void PlayHeal()
        {
            int length = (int)(0.3f * SampleRate);
            float[] samples = new float[length];

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                float envelope = Mathf.Sin(Mathf.Pi * t);
                // Frekuensi menaik lembut dari 400 Hz ke 900 Hz
                float freq = Mathf.Lerp(400.0f, 900.0f, t);
                float sine = Mathf.Sin(Mathf.Tau * freq * i / SampleRate);
                float shimmer = Mathf.Sin(Mathf.Tau * (freq * 1.5f) * i / SampleRate) * 0.3f;
                samples[i] = (sine + shimmer) * envelope * 0.35f;
            }

            PlayBuffer(samples);
        }

        /// <summary>Klik UI: blip pendek dan jelas (~0.06s).</summary>
        public void PlayUiClick()
        {
            int length = (int)(0.06f * SampleRate);
            float[] samples = new float[length];

            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                float envelope = Mathf.Pow(1.0f - t, 2.0f);
                samples[i] = Mathf.Sin(Mathf.Tau * 880.0f * i / SampleRate) * envelope * 0.4f;
            }

            PlayBuffer(samples);
        }

        // --- ENJIN SEMASA RUNTIME ---

        /// <summary>
        /// Menukar sampel float [-1, 1] kepada AudioStreamWav 16-bit PCM mono dan memainkannya.
        /// </summary>
        private void PlayBuffer(float[] samples)
        {
            byte[] pcmData = new byte[samples.Length * 2];
            for (int i = 0; i < samples.Length; i++)
            {
                short clamped = (short)Mathf.Clamp(Mathf.RoundToInt(samples[i] * 32767f), short.MinValue, short.MaxValue);
                pcmData[i * 2] = (byte)(clamped & 0xFF);
                pcmData[i * 2 + 1] = (byte)((clamped >> 8) & 0xFF);
            }

            var wav = new AudioStreamWav
            {
                Format = AudioStreamWav.FormatEnum.Format16Bits,
                MixRate = SampleRate,
                Stereo = false,
                Data = pcmData
            };

            // Satu AudioStreamPlayer baharu setiap mainan supaya SFX bertindih tanpa memotong bunyi lain
            var player = new AudioStreamPlayer();
            player.Stream = wav;
            player.VolumeDb = -6.0f;
            AddChild(player);
            player.Finished += player.QueueFree;
            player.Play();
        }

        // --- PEMANTAU ISYARAT (SIGNAL HOOKS) ---

        private void OnPlayerLeveledUp(int newLevel) => PlayLevelUp();

        private void OnDialogueLineUpdated(string speakerName, string lineText, int currentIndex, int totalLines) => PlayUiClick();

        private void OnQuestAccepted(string questId) => PlayUiClick();

        private void OnQuestCompleted(string questId) => PlayLevelUp();
    }
}
