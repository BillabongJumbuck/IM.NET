using Microsoft.EntityFrameworkCore;
using IMClient.Cache;
using IMClient.Cache.CacheModel;
using System.Collections.Generic;
using IMClient.Model;

namespace IMClient.Cache.Repositories
{
    public class FriendCacheRepository
    {
        private readonly IMClientDbContext _context;

        public FriendCacheRepository()
        {
            _context = new IMClientDbContext();
            _context.Database.EnsureCreated();
        }

        public async Task CacheFriendAsync(string userId, Friend friend)
        {
            var existingCache = await _context.FriendCache
                .FirstOrDefaultAsync(f => f.UserId == userId && f.FriendId == friend.FriendId);

            if (existingCache != null)
            {
                // 更新现有记录
                existingCache.FriendName = friend.Name;
                existingCache.FriendAvatar = friend.Avatar;
                existingCache.LastUpdateTime = DateTime.Now;
            }
            else
            {
                // 创建新记录
                _context.FriendCache.Add(new FriendCache
                {
                    UserId = userId,
                    FriendId = friend.FriendId,
                    FriendName = friend.Name,
                    FriendAvatar = friend.Avatar,
                    LastUpdateTime = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task CacheFriendsAsync(string userId, IEnumerable<Friend> friends)
        {
            foreach (var friend in friends)
            {
                await CacheFriendAsync(userId, friend);
            }
        }

        public async Task<List<Friend>> GetCachedFriendsAsync(string userId)
        {
            var cachedFriends = await _context.FriendCache
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.FriendName)
                .ToListAsync();

            return cachedFriends.Select(cf => new Friend
            {
                FriendId = cf.FriendId,
                Name = cf.FriendName,
                Avatar = cf.FriendAvatar ?? string.Empty,
                IsFriend = true
            }).ToList();
        }

        public async Task ClearUserCacheAsync(string userId)
        {
            var userCache = await _context.FriendCache
                .Where(f => f.UserId == userId)
                .ToListAsync();

            _context.FriendCache.RemoveRange(userCache);
            await _context.SaveChangesAsync();
        }
    }
}
