import { useCallback, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import { useAuth } from './authState'
import i18n from '../../../shared/i18n/i18n'

// Dùng chung cho trang đăng nhập và đăng ký: đổi credential của Google lấy phiên TechForum rồi đi tiếp.
export const useGoogleSignIn = (returnUrl: string) => {
  const { loginWithGoogle } = useAuth()
  const navigate = useNavigate()
  const [error, setError] = useState<string | null>(null)

  const signIn = useCallback(async (credential: string) => {
    setError(null)
    try {
      await loginWithGoogle(credential)
      navigate(returnUrl, { replace: true })
    } catch (requestError) {
      setError(getActionError(requestError, i18n.t('auth:google.error')))
    }
  }, [loginWithGoogle, navigate, returnUrl])

  return { error, signIn }
}
