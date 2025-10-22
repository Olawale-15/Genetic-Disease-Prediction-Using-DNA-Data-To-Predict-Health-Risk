using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Response;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.DTOs;
using Microsoft.ML;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Services
{
    public class DNAPredictionService : IDNAPredictionService
    {
        private readonly IDNASequenceRepository _dNASequenceRepository;
        private readonly MLContext _mlContext;
        private readonly ITransformer _transformer;
        private readonly PredictionEngine<DNAData, DNAOutput> _predictionEngine;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUser _currentUser;
        private readonly IPatientRepository _patientRepository;
        public DNAPredictionService(IDNASequenceRepository dNASequenceRepositor, IUnitOfWork unitOfWork, IUserRepository userRepository, ICurrentUser currentUser, IPatientRepository patientRepository)
        {
            _dNASequenceRepository = dNASequenceRepositor;
            _mlContext = new MLContext();

            var data = new List<DNAData>
            {
                new DNAData { A_Count = 3, T_Count = 2, C_Count = 1, G_Count = 4, Label = "Cancer" },
                new DNAData { A_Count = 1, T_Count = 3, C_Count = 5, G_Count = 2, Label = "Healthy" },
                new DNAData { A_Count = 2, T_Count = 2, C_Count = 2, G_Count = 2, Label = "Diabetes" }
            };

            var trainData = _mlContext.Data.LoadFromEnumerable(data);
            var pipleLine = _mlContext.Transforms.Conversion.MapValueToKey("Label").Append(_mlContext.Transforms.Concatenate("Features", "A_Count", "T_Count", "C_Count", "G_Count")
            ).Append(
                _mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features")
            ).Append(
                _mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel")
            );

            _transformer = pipleLine.Fit(trainData);
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<DNAData, DNAOutput>(_transformer);
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _currentUser = currentUser;
            _patientRepository = patientRepository;
        }
        public async Task<BaseResponse> PredictDisease(Guid dnaId)
        {
            var getCurrentUser = await _userRepository.GetUserAsync(x => x.Email == _currentUser.GetCurrentUser());
            if(getCurrentUser == null)
            {
                return new BaseResponse
                {
                    Message = "User not found",
                    Status = false
                };
            }
            var dna = await _dNASequenceRepository.GetDNASequenceByIdAsync(dnaId);
            if(dna == null)
            {
                return new BaseResponse
                {
                    Message = "Invalid Id",
                    Status = false
                };
            }

            var input = new DNAData
            {
                A_Count = dna.Sequence.Count(c => c == 'A'),
                T_Count = dna.Sequence.Count(c => c == 'T'),
                C_Count = dna.Sequence.Count(c => c == 'C'),
                G_Count = dna.Sequence.Count(c => c == 'G')
            };

            var prediction = _predictionEngine.Predict(input);

            var result = new PredictionResult
            {
                Id = Guid.NewGuid(),
                DNASequenceId = dna.Id,
                PredictedLabel = prediction.PredictedDisease,
                PredictedDisease = prediction.PredictedDisease,
                Probability = prediction.Score,
            };

            await _dNASequenceRepository.AddPredictionResultAsync(result);
            await _unitOfWork.SaveChangesAsync();

            return new BaseResponse
            {
                Message = $"you have {result.PredictedDisease} and the health risk is {prediction.Score}",
                Status = true
            };
        }
        

        public async Task<BaseResponse> UploadDNASequenceAsync(DNADto dnaDto)
        {
            var getCurrentUser = await _userRepository.GetUserAsync(x => x.Email == _currentUser.GetCurrentUser());
            if(getCurrentUser == null)
            {
                return new BaseResponse
                {
                    Message = "User not found",
                    Status = false
                };
            }

            var patientId = await _patientRepository.GetPatientByIdAsync(dnaDto.PatientId);
            if(patientId == null)
            {
                return new BaseResponse
                {
                    Message = "Patient not found",
                    Status = false
                };
            }
            var dna = new DNASequence
            {
                Sequence = dnaDto.Sequence,
                PatientId = patientId.Id
            };
            await _dNASequenceRepository.CreateDNASquenceAsync(dna);
            await _unitOfWork.SaveChangesAsync();
            return new BaseResponse
            {
                Message = "DNA Sequence uploaded successfully",
                Status = true
            };
        }
    }
}
