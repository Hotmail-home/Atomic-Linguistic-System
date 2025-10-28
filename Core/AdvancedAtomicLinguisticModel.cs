using System;
using System.Collections.Generic;
using System.Linq;
using AtomicLinguisticSystem.Models;
using AtomicLinguisticSystem.Utils;

namespace AtomicLinguisticSystem.Core
{
    /// <summary>
    /// النموذج الذري اللغوي المتقدم - Advanced Atomic Linguistic Model
    /// يحول الكلمات إلى جسيمات كمومية مع تفاعلات فيزيائية متقدمة
    /// </summary>
    public class AdvancedAtomicLinguisticModel
    {
        private readonly QuantumFieldSimulator _quantumFieldSimulator;
        private readonly ParticleInteractionEngine _particleInteractionEngine;
        private readonly WaveFunctionCollapse _waveFunctionCollapse;
        private readonly SemanticGravityCalculator _semanticGravityCalculator;
        private readonly Random _quantumRandom;

        public AdvancedAtomicLinguisticModel()
        {
            _quantumFieldSimulator = new QuantumFieldSimulator();
            _particleInteractionEngine = new ParticleInteractionEngine();
            _waveFunctionCollapse = new WaveFunctionCollapse();
            _semanticGravityCalculator = new SemanticGravityCalculator();
            _quantumRandom = new Random();
        }

        /// <summary>
        /// تحويل النص إلى حقول كمومية متقدمة
        /// </summary>
        public QuantumFieldResult ProcessTextToQuantumField(string text)
        {
            try
            {
                var atomicWords = AtomicizeText(text);
                var quantumField = _quantumFieldSimulator.CreateField(atomicWords);
                var interactions = _particleInteractionEngine.CalculateInteractions(quantumField);
                var collapsedStates = _waveFunctionCollapse.CollapseWaveFunctions(quantumField);
                var gravityEffects = _semanticGravityCalculator.CalculateGravityField(collapsedStates);

                return new QuantumFieldResult
                {
                    OriginalText = text,
                    QuantumField = quantumField,
                    ParticleInteractions = new Models.ParticleInteractionResult { 
                        Interactions = new List<Models.ParticleInteraction>(),
                        TotalEnergy = interactions.TotalEnergy,
                        TotalMomentum = 0,
                        InteractionStrength = 1.0,
                        ProcessedAt = DateTime.Now
                    },
                    CollapsedStates = new List<Models.CollapsedQuantumState>(),
                    GravityField = new Models.SemanticGravityField { 
                        GravityMatrix = new double[0,0],
                        Sources = new List<SemanticSource>(),
                        FieldStrength = CalculateFieldStrength(gravityEffects),
                        CalculatedAt = DateTime.Now
                    },
                    CoherenceLevel = CalculateCoherenceLevel(collapsedStates),
                    FieldStrength = CalculateFieldStrength(quantumField),
                    EntanglementMatrix = CalculateEntanglementMatrix(collapsedStates),
                    ProcessingTime = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في معالجة الحقل الكمومي: {ex.Message}");
            }
        }

        /// <summary>
        /// تحويل النص إلى كلمات ذرية متقدمة
        /// </summary>
        private List<AdvancedAtomicWord> AtomicizeText(string text)
        {
            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var atomicWords = new List<AdvancedAtomicWord>();

            for (int i = 0; i < words.Length; i++)
            {
                var word = words[i];
                var atomicWord = CreateAdvancedAtomicWord(word, i);
                atomicWords.Add(atomicWord);
            }

            return atomicWords;
        }

        /// <summary>
        /// إنشاء كلمة ذرية متقدمة
        /// </summary>
        private AdvancedAtomicWord CreateAdvancedAtomicWord(string word, int position)
        {
            // خصائص كمومية متقدمة
            var mass = CalculateQuantumMass(word);
            var charge = CalculateQuantumCharge(word);
            var spin = CalculateQuantumSpin(word);
            var energyLevel = CalculateEnergyLevel(word, position);
            var quantumState = CalculateQuantumState(word);
            var waveFunction = CalculateWaveFunction(word);

            return new AdvancedAtomicWord
            {
                OriginalWord = word,
                Position = position,
                Mass = mass,
                Charge = charge,
                Spin = spin,
                EnergyLevel = energyLevel,
                QuantumState = quantumState,
                WaveFunction = waveFunction,
                Momentum = CalculateMomentum(mass, energyLevel),
                AngularMomentum = CalculateAngularMomentum(spin, energyLevel),
                MagneticMoment = CalculateMagneticMoment(charge, spin),
                Lifetime = CalculateLifetime(energyLevel),
                DecayChannels = CalculateDecayChannels(word),
                InteractionProbability = CalculateInteractionProbability(word),
                CoherenceTime = CalculateCoherenceTime(energyLevel),
                Phase = CalculatePhase(position),
                Amplitude = CalculateAmplitude(word),
                Frequency = CalculateFrequency(word),
                Wavelength = CalculateWavelength(CalculateFrequency(word))
            };
        }

        /// <summary>
        /// حساب الكتلة الكمومية للكلمة
        /// </summary>
        private double CalculateQuantumMass(string word)
        {
            // الكتلة تعتمد على طول الكلمة وتعقيدها
            var baseMass = word.Length * 0.5;
            var complexityFactor = word.Distinct().Count() * 0.1;
            var quantumFluctuation = (_quantumRandom.NextDouble() - 0.5) * 0.1;
            
            return baseMass + complexityFactor + quantumFluctuation;
        }

        /// <summary>
        /// حساب الشحنة الكمومية
        /// </summary>
        private double CalculateQuantumCharge(string word)
        {
            // الشحنة تعتمد على الحروف وتوزيعها
            var vowelCount = word.Count(c => "aeiouAEIOU".Contains(c));
            var consonantCount = word.Length - vowelCount;
            var chargeRatio = (vowelCount - consonantCount) / (double)word.Length;
            
            return chargeRatio * 2.0; // الشحنة الكهربائية normalized
        }

        /// <summary>
        /// حساب السبين الكمومي
        /// </summary>
        private double CalculateQuantumSpin(string word)
        {
            // السبين يعتمد على التركيب الصرفي
            var hasPrefix = word.StartsWith("ال") || word.StartsWith("و") || word.StartsWith("ب");
            var hasSuffix = word.EndsWith("ة") || word.EndsWith("ون") || word.EndsWith("ين");
            
            if (hasPrefix && hasSuffix) return 1.5; // Spin-3/2
            if (hasPrefix || hasSuffix) return 0.5; // Spin-1/2
            return 0.0; // Spin-0
        }

        /// <summary>
        /// حساب مستوى الطاقة
        /// </summary>
        private int CalculateEnergyLevel(string word, int position)
        {
            // مستوى الطاقة يعتمد على الموقع والخصائص
            var baseLevel = Math.Min(position / 3, 7); // Max level 7
            var complexityBonus = word.Length > 5 ? 1 : 0;
            var semanticWeight = GetSemanticWeight(word);
            
            return Math.Min(baseLevel + complexityBonus + semanticWeight, 7);
        }

        /// <summary>
        /// حساب الحالة الكمومية
        /// </summary>
        private QuantumState CalculateQuantumState(string word)
        {
            var states = new[] { 
                QuantumState.Ground, 
                QuantumState.Excited, 
                QuantumState.Superposition, 
                QuantumState.Entangled,
                QuantumState.Virtual,
                QuantumState.Antimatter
            };
            
            var index = (word.Length + word.GetHashCode()) % states.Length;
            return states[Math.Abs(index)];
        }

        /// <summary>
        /// حساب دالة الموجة
        /// </summary>
        private ComplexNumber[] CalculateWaveFunction(string word)
        {
            var nPoints = 16; // Resolution of wave function
            var waveFunction = new ComplexNumber[nPoints];
            
            for (int i = 0; i < nPoints; i++)
            {
                var phase = 2 * Math.PI * i / nPoints;
                var amplitude = Math.Sin(phase * word.Length) * Math.Exp(-Math.Abs(i - nPoints/2) * 0.1);
                waveFunction[i] = new ComplexNumber(amplitude * Math.Cos(phase), amplitude * Math.Sin(phase));
            }
            
            return waveFunction;
        }

        /// <summary>
        /// حساب الزخم
        /// </summary>
        private double CalculateMomentum(double mass, int energyLevel)
        {
            // p = √(2mE) in quantum units
            return Math.Sqrt(2 * mass * energyLevel);
        }

        /// <summary>
        /// حساب الزخم الزاوي
        /// </summary>
        private double CalculateAngularMomentum(double spin, int energyLevel)
        {
            return spin * energyLevel * 0.5; // ℏ units
        }

        /// <summary>
        /// حساب العزم المغناطيسي
        /// </summary>
        private double CalculateMagneticMoment(double charge, double spin)
        {
            return charge * spin * 0.5; // Bohr magneton units
        }

        /// <summary>
        /// حساب عمر الجسيم
        /// </summary>
        private double CalculateLifetime(int energyLevel)
        {
            // الأعلى طاقة = أقصر عمر
            return Math.Exp(-energyLevel * 0.5) * 1000; // in quantum time units
        }

        /// <summary>
        /// حساب قنوات الاضمحلال
        /// </summary>
        private List<string> CalculateDecayChannels(string word)
        {
            var channels = new List<string>();
            
            if (word.Length > 8) channels.Add("fission");
            if (word.Contains("ال")) channels.Add("definite_article_decay");
            if (word.EndsWith("ة")) channels.Add("feminine_termination");
            if (word.Length > 1) channels.Add("phonon_emission");
            
            return channels;
        }

        /// <summary>
        /// حساب احتمالية التفاعل
        /// </summary>
        private double CalculateInteractionProbability(string word)
        {
            var baseProbability = 0.5;
            var lengthFactor = Math.Min(word.Length * 0.05, 0.3);
            var complexityFactor = word.Distinct().Count() * 0.02;
            
            return Math.Min(baseProbability + lengthFactor + complexityFactor, 1.0);
        }

        /// <summary>
        /// حساب زمن التماسك
        /// </summary>
        private double CalculateCoherenceTime(int energyLevel)
        {
            return 100.0 / (1 + energyLevel * 0.1); // Coherence decreases with energy
        }

        /// <summary>
        /// حساب الطور
        /// </summary>
        private double CalculatePhase(int position)
        {
            return (position * Math.PI) % (2 * Math.PI);
        }

        /// <summary>
        /// حساب السعة
        /// </summary>
        private double CalculateAmplitude(string word)
        {
            return Math.Sqrt(word.Length) * 0.3;
        }

        /// <summary>
        /// حساب التردد
        /// </summary>
        private double CalculateFrequency(string word)
        {
            return word.Length * 1.5; // Frequency in quantum units
        }

        /// <summary>
        /// حساب الطول الموجي
        /// </summary>
        private double CalculateWavelength(double frequency)
        {
            return frequency > 0 ? 1.0 / frequency : double.MaxValue;
        }

        /// <summary>
        /// حساب قوة الحقل الكمومي
        /// </summary>
        private double CalculateFieldStrength(LinguisticQuantumField quantumField)
        {
            if (quantumField == null) return 0.0;
            
            // Simple calculation based on field properties
            return quantumField.Intensity * quantumField.Coherence;
        }
        
        /// <summary>
        /// Calculate field strength from semantic gravity field
        /// </summary>
        private double CalculateFieldStrength(SemanticGravityField gravityField)
        {
            if (gravityField == null) return 0.0;
            
            // Calculate based on gravitational effects
            double totalStrength = 0.0;
            
            if (gravityField.States != null)
            {
                totalStrength += gravityField.States.Count * 0.1;
            }
            
            if (gravityField.GravitationalRedshift > 0)
            {
                totalStrength += gravityField.GravitationalRedshift;
            }
            
            if (gravityField.SemanticAttraction != null)
            {
                totalStrength += gravityField.SemanticAttraction.TotalAttraction;
            }
            
            return Math.Min(1.0, totalStrength);
        }
        
        /// <summary>
        /// حساب مستوى التماسك
        /// </summary>
        private double CalculateCoherenceLevel(List<CollapsedQuantumState> states)
        {
            if (states.Count == 0) return 0.0;
            
            var averageCoherence = states.Average(s => s.Coherence);
            var entanglementFactor = CalculateAverageEntanglement(states);
            
            return (averageCoherence + entanglementFactor) / 2.0;
        }

        /// <summary>
        /// حساب مصفوفة التشابك
        /// </summary>
        private double[,] CalculateEntanglementMatrix(List<CollapsedQuantumState> states)
        {
            var n = states.Count;
            var matrix = new double[n, n];
            
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                        matrix[i, j] = 1.0;
                    else
                        matrix[i, j] = CalculateEntanglementStrength(states[i], states[j]);
                }
            }
            
            return matrix;
        }

        /// <summary>
        /// حساب قوة التشابك بين حالتين
        /// </summary>
        private double CalculateEntanglementStrength(CollapsedQuantumState state1, CollapsedQuantumState state2)
        {
            var distance = Math.Abs(state1.Position - state2.Position);
            var energyDiff = Math.Abs(state1.Energy - state2.Energy);
            var spinCorrelation = state1.Spin == state2.Spin ? 1.0 : -0.5;
            
            return Math.Exp(-distance * 0.1) * Math.Exp(-energyDiff * 0.05) * Math.Abs(spinCorrelation);
        }

        /// <summary>
        /// حساب متوسط التشابك
        /// </summary>
        private double CalculateAverageEntanglement(List<CollapsedQuantumState> states)
        {
            var totalEntanglement = 0.0;
            var count = 0;
            
            for (int i = 0; i < states.Count; i++)
            {
                for (int j = i + 1; j < states.Count; j++)
                {
                    totalEntanglement += CalculateEntanglementStrength(states[i], states[j]);
                    count++;
                }
            }
            
            return count > 0 ? totalEntanglement / count : 0.0;
        }

        /// <summary>
        /// الحصول على الوزن الدلالي
        /// </summary>
        private int GetSemanticWeight(string word)
        {
            // كلمات ذات وزن دلالي عالي
            var highWeightWords = new[] { "الله", "القرآن", "الإسلام", "النبي", "الجنة", "النار", "الإيمان", "العلم" };
            var mediumWeightWords = new[] { "الإنسان", "العقل", "القلب", "الروح", "الحياة", "الموت" };
            
            if (highWeightWords.Contains(word)) return 3;
            if (mediumWeightWords.Contains(word)) return 2;
            if (word.Length > 6) return 1;
            return 0;
        }
        
        /// <summary>
        /// Reset advanced atomic linguistic model state
        /// إعادة تعيين حالة النموذج الذري اللغوي المتقدم
        /// </summary>
        public void Reset()
        {
            try
            {
                // Note: Cannot reset readonly _quantumRandom, but we can log the reset
                _quantumFieldSimulator?.Reset();
                _particleInteractionEngine?.Reset();
                _waveFunctionCollapse?.Reset();
                _semanticGravityCalculator?.Reset();

                StaticLogger.LogInformation("AdvancedAtomicLinguisticModel", "Advanced Atomic Linguistic Model reset successfully");
            }
            catch (Exception ex)
            {
                StaticLogger.LogError("AdvancedAtomicLinguisticModel", $"Failed to reset advanced atomic linguistic model: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// كلمة ذرية متقدمة
    /// </summary>
    public class AdvancedAtomicWord
    {
        public string OriginalWord { get; set; }
        public int Position { get; set; }
        public double Mass { get; set; }
        public double Charge { get; set; }
        public double Spin { get; set; }
        public int EnergyLevel { get; set; }
        public QuantumState QuantumState { get; set; }
        public ComplexNumber[] WaveFunction { get; set; }
        public double Momentum { get; set; }
        public double AngularMomentum { get; set; }
        public double MagneticMoment { get; set; }
        public double Lifetime { get; set; }
        public List<string> DecayChannels { get; set; }
        public double InteractionProbability { get; set; }
        public double CoherenceTime { get; set; }
        public double Phase { get; set; }
        public double Amplitude { get; set; }
        public double Frequency { get; set; }
        public double Wavelength { get; set; }
    }
}