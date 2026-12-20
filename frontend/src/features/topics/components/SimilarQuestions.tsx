import Box from '@mui/material/Box'
import MuiLink from '@mui/material/Link'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { appRoutes } from '../../../app/appRoutes'
import { useSimilarQuestions } from '../hooks/similarQuestions'

// Gợi ý dưới ô tiêu đề khi đặt câu hỏi: có thể đã có người hỏi câu giống vậy.
export const SimilarQuestions = ({ title }: { title: string }) => {
  const { t } = useTranslation('topics')
  const questions = useSimilarQuestions(title)

  return (
    // Vùng aria-live luôn có mặt thì trình đọc màn hình mới đọc khi gợi ý hiện ra.
    <div aria-live="polite">
      {questions.length > 0 && (
        <Box sx={{ p: 2, border: 1, borderColor: 'var(--color-primary-border)', borderRadius: 2, bgcolor: 'var(--color-primary-soft)' }}>
          <Typography component="h2" sx={{ color: 'var(--color-heading)', fontSize: '0.875rem', fontWeight: 700 }}>{t('similar.title')}</Typography>
          <Typography color="text.secondary" sx={{ fontSize: '0.8125rem' }}>{t('similar.hint')}</Typography>
          <Box component="ul" sx={{ m: 0, mt: 1.5, p: 0, display: 'grid', gap: 1.25, listStyle: 'none' }}>
            {questions.map((question) => (
              <li key={question.id}>
                {/* Mở tab mới để không mất câu hỏi đang viết. */}
                <MuiLink href={appRoutes.topic(question.id)} rel="noopener" sx={{ fontSize: '0.875rem', fontWeight: 600, overflowWrap: 'anywhere' }} target="_blank" underline="hover">
                  {question.title}<span className="sr-only"> {t('similar.newTab')}</span>
                </MuiLink>
                <Typography color="text.secondary" component="span" sx={{ display: 'block', fontSize: '0.75rem' }}>
                  {t('highlights.answers', { count: question.answerCount })}
                  {question.isSolved && <Box component="span" sx={{ ml: 1, color: 'var(--color-solved)', fontWeight: 700 }}>{t('summary.solved')}</Box>}
                </Typography>
              </li>
            ))}
          </Box>
        </Box>
      )}
    </div>
  )
}
