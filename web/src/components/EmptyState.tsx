import './EmptyState.css'
type EmptyStateProps={
    text:string
    icon?:string
    actionlabel?:string
    onAction?:() =>void
}

export default function EmptyState({ text,icon='🎮',actionlabel,onAction }: EmptyStateProps) {
    return(
        <div className="empty-state">
            <span className="empty-state_icon" aria-hidden="true">{icon}</span>
            <p className="empty-state_text">{text}</p>
            {actionlabel && onAction &&(
                <button className="empty-state_button" onClick={onAction}>
                    {actionlabel}
                </button>    
            )}
        </div>
    )
}
