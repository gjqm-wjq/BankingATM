using System;
using System.IO;
using System.Media;
using System.Speech.Synthesis;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BankingATM_254445Q
{
    internal static class SpeechManager
    {
        private const int SpeechRate = -1;
        private const int SpeechVolume = 100;
        private const int SpeechDelayMilliseconds = 700;
        private const int SampleRate = 44100;

        private static readonly object speechLock = new object();
        private static readonly SpeechSynthesizer sharedSpeaker =
            new SpeechSynthesizer();

        public static void StopAll()
        {
            ExecuteSafely(() =>
            {
                lock (speechLock)
                {
                    sharedSpeaker.SpeakAsyncCancelAll();
                }
            });
        }

        public static void Say(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            ExecuteSafely(() =>
            {
                lock (speechLock)
                {
                    ConfigureSpeaker(sharedSpeaker);
                    sharedSpeaker.SpeakAsyncCancelAll();
                    sharedSpeaker.SpeakAsync(CreatePrompt(message));
                }
            });
        }

        public static Task SayAndWait(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Task.CompletedTask;
            }

            return Task.Run(() =>
            {
                ExecuteSafely(() =>
                {
                    lock (speechLock)
                    {
                        ConfigureSpeaker(sharedSpeaker);
                        sharedSpeaker.SpeakAsyncCancelAll();
                        sharedSpeaker.Speak(CreatePrompt(message));
                    }
                });
            });
        }

        public static void SayBirthdayMessage(string customerName)
        {
            StopAll();

            Task.Run(() =>
            {
                ExecuteSafely(() =>
                {
                    SpeakSynchronously(
                        "Happy Birthday " + customerName + "."
                    );

                    PlayBirthdaySong(CancellationToken.None);

                    SpeakSynchronously(
                        "Please select your transaction."
                    );
                });
            });
        }

        public static void PlayBirthdaySong(CancellationToken cancellationToken)
        {
            PlayNote(264, 250, cancellationToken);
            PlayNote(264, 250, cancellationToken);
            PlayNote(297, 500, cancellationToken);
            PlayNote(264, 500, cancellationToken);
            PlayNote(352, 500, cancellationToken);
            PlayNote(330, 900, cancellationToken);

            Rest(200, cancellationToken);

            PlayNote(264, 250, cancellationToken);
            PlayNote(264, 250, cancellationToken);
            PlayNote(297, 500, cancellationToken);
            PlayNote(264, 500, cancellationToken);
            PlayNote(396, 500, cancellationToken);
            PlayNote(352, 900, cancellationToken);

            Rest(200, cancellationToken);

            PlayNote(264, 250, cancellationToken);
            PlayNote(264, 250, cancellationToken);
            PlayNote(528, 500, cancellationToken);
            PlayNote(440, 500, cancellationToken);
            PlayNote(352, 500, cancellationToken);
            PlayNote(330, 500, cancellationToken);
            PlayNote(297, 900, cancellationToken);

            Rest(200, cancellationToken);

            PlayNote(466, 250, cancellationToken);
            PlayNote(466, 250, cancellationToken);
            PlayNote(440, 500, cancellationToken);
            PlayNote(352, 500, cancellationToken);
            PlayNote(396, 500, cancellationToken);
            PlayNote(352, 1000, cancellationToken);
        }

        private static void SpeakSynchronously(string message)
        {
            using (SpeechSynthesizer speaker = new SpeechSynthesizer())
            {
                ConfigureSpeaker(speaker);
                speaker.Speak(CreatePrompt(message));
            }
        }

        private static void ConfigureSpeaker(SpeechSynthesizer speaker)
        {
            speaker.Rate = SpeechRate;
            speaker.Volume = SpeechVolume;
        }

        private static PromptBuilder CreatePrompt(string message)
        {
            PromptBuilder prompt = new PromptBuilder();

            // The silent pause prevents the speech engine from cutting off initial words.
            prompt.AppendBreak(
                TimeSpan.FromMilliseconds(SpeechDelayMilliseconds)
            );

            prompt.AppendText(message);

            return prompt;
        }

        private static void PlayNote(
            int frequency,
            int durationMilliseconds,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            using (MemoryStream toneStream =
                   CreateToneWav(frequency, durationMilliseconds))
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                using (SoundPlayer player = new SoundPlayer(toneStream))
                {
                    player.PlaySync();
                }
            }
        }

        private static void Rest(
            int durationMilliseconds,
            CancellationToken cancellationToken)
        {
            int elapsedMilliseconds = 0;

            while (elapsedMilliseconds < durationMilliseconds)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                Thread.Sleep(50);
                elapsedMilliseconds += 50;
            }
        }

        /*
         * Generates each birthday-song note in memory, allowing the song
         * to play without requiring an external audio file.
         */
        private static MemoryStream CreateToneWav(
            int frequency,
            int durationMilliseconds)
        {
            const short bitsPerSample = 16;
            const short channels = 1;

            int sampleCount =
                (int)(SampleRate * durationMilliseconds / 1000.0);

            int byteRate =
                SampleRate * channels * bitsPerSample / 8;

            short blockAlign =
                (short)(channels * bitsPerSample / 8);

            int dataSize = sampleCount * blockAlign;

            MemoryStream stream = new MemoryStream();

            using (BinaryWriter writer =
                   new BinaryWriter(stream, Encoding.UTF8, true))
            {
                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + dataSize);
                writer.Write(new[] { 'W', 'A', 'V', 'E' });

                writer.Write(new[] { 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);
                writer.Write(channels);
                writer.Write(SampleRate);
                writer.Write(byteRate);
                writer.Write(blockAlign);
                writer.Write(bitsPerSample);

                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(dataSize);

                double amplitude = 0.35 * short.MaxValue;
                int fadeSamples = SampleRate / 100;

                for (int sampleIndex = 0;
                     sampleIndex < sampleCount;
                     sampleIndex++)
                {
                    double time =
                        (double)sampleIndex / SampleRate;

                    double fade = 1.0;

                    if (sampleIndex < fadeSamples)
                    {
                        fade =
                            (double)sampleIndex / fadeSamples;
                    }
                    else if (sampleIndex >
                             sampleCount - fadeSamples)
                    {
                        fade =
                            (double)(sampleCount - sampleIndex) /
                            fadeSamples;
                    }

                    short sample =
                        (short)(
                            amplitude *
                            fade *
                            Math.Sin(
                                2 *
                                Math.PI *
                                frequency *
                                time
                            )
                        );

                    writer.Write(sample);
                }

                writer.Flush();
            }

            stream.Position = 0;
            return stream;
        }

        private static void ExecuteSafely(Action audioAction)
        {
            try
            {
                audioAction();
            }
            catch
            {
                // Audio errors must not interrupt or close the ATM application.
            }
        }
    }
}