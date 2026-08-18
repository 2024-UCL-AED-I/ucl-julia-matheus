/**
 * Aviso discreto exigido em toda a aplicação: conteúdo educacional, não é
 * diagnóstico. Usado no rodapé de telas-chave — não é invasivo.
 */
export default function EducationalNotice({ className = '' }: { className?: string }) {
  return (
    <p className={`text-[11px] text-gray-500 leading-relaxed ${className}`}>
      ℹ️ Conteúdo com finalidade educacional. Não substitui avaliação, diagnóstico
      ou orientação de profissionais de saúde.
    </p>
  )
}
