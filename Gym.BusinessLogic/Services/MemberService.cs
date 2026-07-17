using Gym.BusinessLogic.ViewModel.Members;
using Gym.DataAccess.Repositries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Gym.BusinessLogic.Services
{
    public class MemberService(IMemberRepository memberRepository) : IMemberService
    {
        public async Task<IEnumerable<MemberIndexViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {
           var members = await memberRepository.GetAllAsync(cancellationToken);

            return members.Select(m => new MemberIndexViewModel
            {
                Id = m.Id,
                Name = m.Name,

                Email = m.Email,

                Phone = m.Phone,

                PhotoUrl = m.Photo,
                JoinDate = DateOnly.FromDateTime(m.JoinDate)


            });

        }

    }
}
// bll => Repository  => you can test withot database 