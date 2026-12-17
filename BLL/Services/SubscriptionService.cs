using AutoMapper;
using BLL.DTO;
using DLL.Repository;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace BLL.Services
{
    public class SubscriptionService
    {
        private readonly ISubscriptionPlanRepository _subPlanRepository;
        private readonly IUserSubscriptionRepository _userSubRepository;
        private readonly IMapper _mapper;
        public SubscriptionService(ISubscriptionPlanRepository subPlanRepository, IUserSubscriptionRepository userSubRepository, IMapper mapper)
        {
            _subPlanRepository = subPlanRepository;
            _userSubRepository = userSubRepository;
            _mapper = mapper;
        }

        public async Task<List<SubscriptionPlanDto>> GetAllPlansAsync() => _mapper.Map<List<SubscriptionPlanDto>>(await _subPlanRepository.GetAllAsync());
        public async Task<SubscriptionPlanDto?> GetPlanByIdAsync(int id) => _mapper.Map<SubscriptionPlanDto>(await _subPlanRepository.GetByIdAsync(id));
        public async Task<UserSubscriptionDto?> GetMySubscriptionAsync(string userId) 
        {
            var subscription = (await _userSubRepository.GetByUserIdAsync(userId)).FirstOrDefault();

            return _mapper.Map<UserSubscriptionDto>(subscription);
        }
        public async Task<int> SubscribeAsync(string userId, int planId)
        {
            var selectedPlan = await _subPlanRepository.GetByIdAsync(planId);
            if (selectedPlan == null) // not found
            {
                return 404; 
            }
            if (selectedPlan.Level == SubscriptionLevel.Free || selectedPlan.Price <= 0 || selectedPlan.DurationDays <= 0) // we validate the selected plan, I dont want to create validator for bll, I think those 3 checks are fine
            {
                return 400; // bad request
            }
            var existingUserSub = (await _userSubRepository.GetByUserIdAsync(userId)).FirstOrDefault();
            var now = DateTime.UtcNow; // there are can be miliseconds difference if we use DateTime.UtcNow at 46 and 47
            if (existingUserSub == null) // we create new user's subscription
            {
                var newSubscription = new UserSubscription
                {
                    UserId = userId,
                    SubscriptionPlanId = planId,
                    ExpiresAtUtc = now.AddDays(selectedPlan.DurationDays),
                    StartedAtUtc = now
                };
                await _userSubRepository.CreateAsync(newSubscription);
                await _userSubRepository.SaveChangesAsync();
                return 201; // created
            } else if (existingUserSub.ExpiresAtUtc > now) // we renew user's active subscription if it didn't expire
            {
                existingUserSub.SubscriptionPlanId = selectedPlan.Id;
                existingUserSub.ExpiresAtUtc = existingUserSub.ExpiresAtUtc.AddDays(selectedPlan.DurationDays);
                //await _userSubRepository.UpdateAsync(activeUserSub);
                // activeUserSub being trcaked
                await _userSubRepository.SaveChangesAsync();
                return 200; // ok
            } else // renew user's sub but sub is exipred
            {
                existingUserSub.SubscriptionPlanId = selectedPlan.Id;
                existingUserSub.StartedAtUtc = now;
                existingUserSub.ExpiresAtUtc = now.AddDays(selectedPlan.DurationDays);

                await _userSubRepository.SaveChangesAsync();
                return 200;
            }
        }

        public async Task<bool> CanWatchMovieAsync(string userId, SubscriptionLevel requiredLevel)
        {
            var activeUserSub = await _userSubRepository.GetActiveSubscriptionAsync(userId);
            var userLevel = activeUserSub?.SubscriptionPlan.Level ?? SubscriptionLevel.Free; // if user doesn't has sub, then free, cuz it by default

            return (int)userLevel >= (int)requiredLevel; // Enums require int casting to be compared
        }

    }
}
