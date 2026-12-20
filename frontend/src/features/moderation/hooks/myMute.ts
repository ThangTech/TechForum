import { useQuery } from '@tanstack/react-query'
import { useUserScope, userKey } from '../../auth/hooks/userScope'
import { getMyMute } from '../api/myMute'
import { timeUntilExpiry } from '../utils/muteExpiry'

export const myMuteKey = (scope: string) => userKey(scope, 'my-mute')

export const useMyMute = () => {
  const { scope, isReady, isSignedIn } = useUserScope()

  return useQuery({
    queryKey: myMuteKey(scope),
    queryFn: ({ signal }) => getMyMute(signal),
    enabled: isReady && isSignedIn,
    staleTime: Infinity,
    // Hỏi lại đúng lúc hết hạn để thanh báo tự biến mất.
    refetchInterval: (query) => timeUntilExpiry(query.state.data?.expiresAtUtc ?? null, Date.now()),
  })
}
